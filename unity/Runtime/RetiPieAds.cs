using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace RetiPie
{
	/// <summary>
	/// Ads namespace — rewarded and interstitial. Banner APIs are intentionally
	/// omitted; the platform renders ads natively outside the game view.
	/// </summary>
	public static class RetiPieAds
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		[DllImport("__Internal")] private static extern int RetiPie_IsAvailable();
		[DllImport("__Internal")] private static extern int RetiPie_AdsIsAvailable();
		[DllImport("__Internal")] private static extern int RetiPie_AdsHasConsent();
		[DllImport("__Internal")] private static extern void RetiPie_AdsShowRewarded(string requestId, string placement, string gameObjectName, string methodName);
		[DllImport("__Internal")] private static extern void RetiPie_AdsShowInterstitial(string requestId, string placement, string gameObjectName, string methodName);
#else
		private static int RetiPie_IsAvailable() => 0;
		private static int RetiPie_AdsIsAvailable() => 0;
		private static int RetiPie_AdsHasConsent() => 0;
		private static void RetiPie_AdsShowRewarded(string _, string __, string ___, string ____) { }
		private static void RetiPie_AdsShowInterstitial(string _, string __, string ___, string ____) { }
#endif

		private static int _requestSeq;

		/// <summary>True when `window.retipie` has been installed by the platform.</summary>
		public static bool IsBridgeReady() => RetiPie_IsAvailable() == 1;

		/// <summary>True when the platform has an ad available right now.</summary>
		public static bool IsAvailable() => RetiPie_AdsIsAvailable() == 1;

		/// <summary>True when the player has granted ad consent.</summary>
		public static bool HasConsent() => RetiPie_AdsHasConsent() == 1;

		/// <summary>Shows a rewarded ad; awaits platform result.</summary>
		public static Task<RewardResult> ShowRewarded(string placement = null)
		{
			if (!IsBridgeReady()) return Task.FromResult(new RewardResult(false, false, "not_available"));
			var tcs = new TaskCompletionSource<RewardResult>();
			var requestId = NextRequestId();
			RetiPieCallbackRelay.Instance.RegisterAdCallback(requestId, payload =>
			{
				tcs.TrySetResult(ParseRewardPayload(payload));
			});
			RetiPie_AdsShowRewarded(
				requestId,
				placement ?? string.Empty,
				RetiPieCallbackRelay.Instance.GameObjectName,
				nameof(RetiPieCallbackRelay.OnAdResult));
			return tcs.Task;
		}

		/// <summary>Shows an interstitial; awaits platform result.</summary>
		public static Task<ShowResult> ShowInterstitial(string placement = null)
		{
			if (!IsBridgeReady()) return Task.FromResult(new ShowResult(false, "not_available"));
			var tcs = new TaskCompletionSource<ShowResult>();
			var requestId = NextRequestId();
			RetiPieCallbackRelay.Instance.RegisterAdCallback(requestId, payload =>
			{
				tcs.TrySetResult(ParseShowPayload(payload));
			});
			RetiPie_AdsShowInterstitial(
				requestId,
				placement ?? string.Empty,
				RetiPieCallbackRelay.Instance.GameObjectName,
				nameof(RetiPieCallbackRelay.OnAdResult));
			return tcs.Task;
		}

		private static string NextRequestId()
		{
			_requestSeq += 1;
			return $"u_{_requestSeq}_{Environment.TickCount}";
		}

		private static RewardResult ParseRewardPayload(string payload)
		{
			var parts = payload.Split('|');
			if (parts.Length < 3) return new RewardResult(false, false, "load_failed");
			var completed = parts[0] == "true";
			var rewardGranted = parts[1] == "true";
			var errorCode = parts.Length >= 3 && parts[2].Length > 0 ? parts[2] : null;
			return new RewardResult(completed, rewardGranted, errorCode);
		}

		private static ShowResult ParseShowPayload(string payload)
		{
			var parts = payload.Split('|');
			if (parts.Length < 2) return new ShowResult(false, "load_failed");
			var completed = parts[0] == "true";
			var errorCode = parts.Length >= 2 && parts[1].Length > 0 ? parts[1] : null;
			return new ShowResult(completed, errorCode);
		}
	}
}
