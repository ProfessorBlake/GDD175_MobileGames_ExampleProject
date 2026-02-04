using System.Collections;
using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UnityConsent;

namespace Game
{
	public class AnalyticsManager : MonoBehaviour
	{
		private void Start()
		{
			//Init analytics service
			UnityServices.InitializeAsync();

			// Allow consent for analytics, deny for ads
			EndUserConsent.SetConsentState(new ConsentState
			{
				AnalyticsIntent = ConsentStatus.Granted,
				AdsIntent = ConsentStatus.Granted
			});
			Debug.Log($"AnalyticsManager:: AnalyticsIntent = {EndUserConsent.GetConsentState().AnalyticsIntent}");
		}

		public static void RecordEndRun(int score)
		{
			RunEndEvent evnt = new RunEndEvent()
			{
				UserScore = score
			};

			AnalyticsService.Instance.RecordEvent(evnt);
			Debug.Log($"AnalyticsManager:: UserScore recorded: {score}");
		}
	}
}
