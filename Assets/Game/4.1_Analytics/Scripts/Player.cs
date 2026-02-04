using TMPro;
using UnityEngine;

namespace Game.PipeGame
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private Vector3 dir;
        [SerializeField] private float speed = 1f;
        [SerializeField] private float colliderSize = 0.1f;
        [SerializeField] private float speedIncrease = 0.5f;
        [SerializeField] private Camera cam;
        [SerializeField] private float camZoomRate;

        [Header("Score")]
        [SerializeField] private float multIncrease;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text multText;
        [SerializeField] private GameObject retryButton;

        [Header("SFX")]
        [SerializeField] private AudioClip sfxSwipe;
		[SerializeField] private AudioClip sfxBoost;
		[SerializeField] private AudioClip sfxGameOver;

		private float camZoomTarget;
        private float score = 0;
        private float mult = 1.0f;

		private void Start()
		{
            camZoomTarget = cam.orthographicSize;
		}

		private void Update()
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, colliderSize);
            if (hit != null)
            {
                // End run
                if (!hit.isTrigger)
                {
                    retryButton.SetActive(true);
                    this.enabled = false;
                    scoreText.color = Color.yellow;
                    multText.color = Color.yellow;
                    AnalyticsManager.RecordEndRun( Mathf.CeilToInt( score ) );
                    AudioSource.PlayClipAtPoint(sfxGameOver, transform.position);
                }
                else // Speed boost
                {
                    speed += speedIncrease;
                    camZoomTarget = 3.5f + speed * camZoomRate;
                    hit.enabled = false;
                    mult += multIncrease;
                    multText.text = "x" + mult.ToString("F2");
					AudioSource.PlayClipAtPoint(sfxBoost, transform.position);
				}
            }

            if (Input.touchCount > 0 && Input.touches[0].deltaPosition.magnitude > 0)
            {
                if (Mathf.Abs(Input.touches[0].deltaPosition.x) > Mathf.Abs(Input.touches[0].deltaPosition.y))
                {
                    dir = new Vector3(Mathf.Sign(Input.touches[0].deltaPosition.x), 0, 0).normalized;
                }
                else
                {
                    dir = new Vector3(0, Mathf.Sign(Input.touches[0].deltaPosition.y), 0).normalized;
                }
                if (Input.touches[0].phase == TouchPhase.Ended)
				{
					AudioSource.PlayClipAtPoint(sfxSwipe, transform.position);
				}
			}

			if (Vector2.Dot(dir, Vector2.up) < 0)
			{
				dir.y = 0;
			}

			transform.position += dir * speed * Time.deltaTime;

			cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, camZoomTarget, Time.deltaTime);

            score += 5 * mult * Time.deltaTime;
            scoreText.text = Mathf.Ceil(score).ToString("N0");
		}

		private void OnDrawGizmos()
		{
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, colliderSize);
		}
	}
}