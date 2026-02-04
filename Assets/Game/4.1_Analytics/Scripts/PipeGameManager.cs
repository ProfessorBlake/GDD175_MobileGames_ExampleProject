using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.PipeGame
{
    public class PipeGameManager : MonoBehaviour
    {
        [SerializeField] private Pipe[] pipePrefabs;
		[SerializeField] private List<Pipe> pipes = new List<Pipe>();
		[SerializeField] private Transform playerTrans;

		private void Start()
		{
			pipes.Add( Instantiate(pipePrefabs[0], Vector3.zero, Quaternion.identity) ); // Start with vert pipe

			for (int i = 1;i < 50; i++)
			{
				Pipe p = pipes[i-1].ValidEndPipes[Random.Range(0, pipes[i - 1].ValidEndPipes.Length)];
				pipes.Add( Instantiate(p, pipes[i - 1].transform.position + pipes[i - 1].End - p.Origin, p.transform.rotation) );
			}
		}

		private void Update()
		{
			ResetPipes();
		}

		private void ResetPipes()
		{
			for (int i = pipes.Count-1; i >= 0; i--)  // Check if pipe is off screen
			{
				if (pipes[i].transform.position.y < playerTrans.position.y - 10)
				{
					Destroy(pipes[i].gameObject);
					pipes.RemoveAt(i);
					Pipe p = pipes[pipes.Count-1].ValidEndPipes[Random.Range(0, pipes[pipes.Count - 1].ValidEndPipes.Length)];
					pipes.Add(Instantiate(p, pipes[pipes.Count - 1].transform.position + pipes[pipes.Count - 1].End - p.Origin, p.transform.rotation));
				}				
			}
		}

		public void RestartGame()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		}
	}
}