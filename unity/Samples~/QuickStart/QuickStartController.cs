using UnityEngine;
using RetiPie;

/// <summary>
/// Minimal example showing rewarded ads, score submission, and pause handling.
/// Attach to any GameObject in your scene.
/// </summary>
public class QuickStartController : MonoBehaviour
{
	private void Start()
	{
		RetiPieGame.ConfigureDefaultLeaderboard();
		RetiPieAnalytics.LoadingProgress(100);
		RetiPieAnalytics.GameplayStart();
		RetiPieGame.Subscribe(
			onPause: () => Debug.Log("Game paused by player"),
			onResume: () => Debug.Log("Game resumed by player"));
	}

	public async void OnReviveButtonClicked()
	{
		if (!RetiPieAds.IsAvailable())
		{
			Debug.Log("No ad available — show restart screen");
			return;
		}
		var result = await RetiPieAds.ShowRewarded("revive");
		if (result.RewardGranted)
		{
			Debug.Log("Player watched the ad — respawn them");
		}
		else
		{
			Debug.Log($"Reward not granted: {result.ErrorCode}");
		}
	}

	public void OnRunEnded(int finalScore)
	{
		RetiPieLeaderboards.SubmitScore(finalScore);
		RetiPieAnalytics.GameplayStop();
	}
}
