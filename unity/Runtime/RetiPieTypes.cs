namespace RetiPie
{
	/// <summary>
	/// Result of a rewarded ad request.
	/// </summary>
	public readonly struct RewardResult
	{
		public readonly bool Completed;
		public readonly bool RewardGranted;
		public readonly string ErrorCode;

		public RewardResult(bool completed, bool rewardGranted, string errorCode)
		{
			Completed = completed;
			RewardGranted = rewardGranted;
			ErrorCode = errorCode;
		}
	}

	/// <summary>
	/// Result of an interstitial ad request (no reward payload).
	/// </summary>
	public readonly struct ShowResult
	{
		public readonly bool Completed;
		public readonly string ErrorCode;

		public ShowResult(bool completed, string errorCode)
		{
			Completed = completed;
			ErrorCode = errorCode;
		}
	}
}
