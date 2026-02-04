using Unity.VisualScripting;
using UnityEngine;

namespace Game.PipeGame
{
    public class Pipe : MonoBehaviour
	{
		public Vector3 Origin => origin;
		public Vector3 End => end;
		public Pipe[] ValidEndPipes => validEndPipes;

        [SerializeField] private Vector3 origin;
		[SerializeField] private Vector3 end;
		[SerializeField] private Pipe[] validEndPipes;

		private void Start()
		{
			if(Random.value > 0.9)
			{
				GetComponent<SpriteRenderer>().color = Color.red;
				BoxCollider2D col = transform.AddComponent<BoxCollider2D>();
				col.isTrigger = true;
			}
		}

		private void OnDrawGizmos()
		{
			Gizmos.color = Color.green;
			Gizmos.DrawCube(transform.position +  origin, Vector3.one * 0.1f);
			Gizmos.color = Color.red;
			Gizmos.DrawCube(transform.position + end, Vector3.one * 0.1f);
		}
	}
}