using System;
using System.Runtime.InteropServices;

namespace RetiPie
{
	/// <summary>
	/// Game lifecycle namespace — game-driven pause/resume for pause menus
	/// and cutscenes. Platform-initiated pauses (swipe, backgrounding) do NOT
	/// fire these events; the platform freezes your game automatically and
	/// transparently.
	/// </summary>
	public static class RetiPieGame
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		[DllImport("__Internal")] private static extern void RetiPie_GamePause();
		[DllImport("__Internal")] private static extern void RetiPie_GameResume();
		[DllImport("__Internal")] private static extern void RetiPie_GameConfigureDefaultLeaderboard();
		[DllImport("__Internal")] private static extern void RetiPie_GameSubscribe(string gameObjectName, string pauseMethod, string resumeMethod);
#else
		private static void RetiPie_GamePause() { }
		private static void RetiPie_GameResume() { }
		private static void RetiPie_GameConfigureDefaultLeaderboard() { }
		private static void RetiPie_GameSubscribe(string _, string __, string ___) { }
#endif

		/// <summary>
		/// Pause the game with the same freeze RetiPie uses. This also stops Unity's
		/// player loop: Update, input and UI don't run until Resume() is called from
		/// outside Unity. For an in-game pause menu, set Time.timeScale = 0 instead.
		/// </summary>
		public static void Pause() => RetiPie_GamePause();

		/// <summary>Resume the game.</summary>
		public static void Resume() => RetiPie_GameResume();

		/// <summary>Declare the default all-time leaderboard. Call once when your game starts.</summary>
		public static void ConfigureDefaultLeaderboard() => RetiPie_GameConfigureDefaultLeaderboard();

		/// <summary>
		/// Subscribe to game-initiated pause/resume callbacks. Call once at
		/// startup. There is no unsubscribe — the relay persists for the
		/// session and only fires for transitions triggered by Pause()/Resume().
		/// </summary>
		public static void Subscribe(Action onPause, Action onResume)
		{
			RetiPieCallbackRelay.Instance.SubscribeGameLifecycle(onPause, onResume);
			RetiPie_GameSubscribe(
				RetiPieCallbackRelay.Instance.GameObjectName,
				nameof(RetiPieCallbackRelay.OnGamePause),
				nameof(RetiPieCallbackRelay.OnGameResume));
		}
	}
}
