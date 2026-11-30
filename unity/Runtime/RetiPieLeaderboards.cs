using System.Runtime.InteropServices;

namespace RetiPie
{
	/// <summary>
	/// Leaderboards namespace — submit player scores to RetiPie leaderboards.
	/// </summary>
	public static class RetiPieLeaderboards
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		[DllImport("__Internal")] private static extern void RetiPie_LeaderboardsSubmitScore(int score);
#else
		private static void RetiPie_LeaderboardsSubmitScore(int _) { }
#endif

		/// <summary>Report the player's final score for a run.</summary>
		public static void SubmitScore(int score) => RetiPie_LeaderboardsSubmitScore(score);
	}
}
