using System;
using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace exploration
{
    public class GPButtonCustomDoor : GoPointerButton
    {
		public Transform importedActualBoat;
		public BoatEmbarkCollider embarkCol;
		private Transform walkCol;
		public float slideDistance;
		private bool open;
		private bool inMotion;
		public InteriorEffectsTrigger[] interiorAudios;
		public float angle;

		public void Setup()
		{
			// if door belongs to an object which is an option part, add the walkCol door to the list of parts
			BoatPartOption option = transform.parent.GetComponent<BoatPartOption>();
			

			transform.parent = importedActualBoat;
			BoxCollider component = GetComponent<BoxCollider>();
			BoxCollider boxCollider = new GameObject("trapdoor").AddComponent<BoxCollider>();
			boxCollider.center = component.center;
			boxCollider.size = component.size;
			boxCollider.transform.parent = embarkCol.walkCollider;
			boxCollider.transform.localPosition = transform.localPosition;
			boxCollider.transform.localRotation = transform.localRotation;
			boxCollider.transform.localScale = transform.localScale;
			walkCol = boxCollider.transform;

			// continue if door belongs to an object which is an option part
			if (option)
			{
				Array.Resize(ref option.childOptions, option.childOptions.Length + 1);
				option.childOptions[option.childOptions.Length - 1] = boxCollider.gameObject;
			}
		}

		public bool IsOpen()
        {
            return open;
        }

		public override void OnActivate()
		{
			if (inMotion)
			{
				return;
			}
			if (open)
			{
				StartCoroutine(OpenOrClose(-1));
				return;
			}
			StartCoroutine(OpenOrClose(1));
		}

		private IEnumerator OpenOrClose(int direction)
		{
			inMotion = true;
			
			// if gunport
			Match match = Regex.Match(name, @"\((\d+)\)");

			if (direction > 0)
			{
				open = true;

				// activate flooding
				if (match.Success)
				{
					int number = int.Parse(match.Groups[1].Value);
					
					Transform flood = Main.cagafuego.transform.Find($"overflow gunport ({number})");
					flood.gameObject.SetActive(true);
					ParticleSystem particles = flood.GetComponent<ParticleSystem>();
					ParticleSystem.EmissionModule emissions = particles.emission;
					emissions.enabled = false;
					emissions.enabled = true;
				}
				
			}
			else
			{
				open = false;

				// deactive flooding
				if (match.Success)
				{
					int number = int.Parse(match.Groups[1].Value);

					Main.cagafuego.transform.Find($"overflow gunport ({number})").gameObject.SetActive(false);
				}
			}

			//InteriorEffectsTrigger[] array = interiorAudios;

			//for (int i = 0; i < array.Length; i++)
			//{
			//	array[i].Refresh();
			//}

			float progress = 0f;

			while (progress < angle)
			{
				float num = Time.deltaTime * 125f;

				if (progress + num > angle)
				{
					num = angle - progress;
				}

				if (slideDistance != 0f)
				{
					transform.Translate(Vector3.up * (float)direction * num * slideDistance / angle, Space.Self);
					walkCol.localPosition = transform.localPosition;
				}
				else
				{
					transform.Rotate(Vector3.up, num * (float)(-(float)direction), Space.Self);
					walkCol.localRotation = transform.localRotation;
				}

				progress += num;

				yield return new WaitForEndOfFrame();
			}

			inMotion = false;

			yield break;
		}
	}
}
