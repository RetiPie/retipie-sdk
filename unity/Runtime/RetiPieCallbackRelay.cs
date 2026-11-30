using System;
using System.Collections.Generic;
using UnityEngine;

namespace RetiPie
{
	/// <summary>
	/// Singleton MonoBehaviour that receives SendMessage callbacks from the JSLib
	/// and dispatches them back to C# continuations. A single hidden GameObject
	/// named "RetiPieCallbacks" is created on first SDK call.
	/// </summary>
	internal sealed class RetiPieCallbackRelay : MonoBehaviour
	{
		private const string RelayObjectName = "RetiPieCallbacks";

		private static RetiPieCallbackRelay _instance;
		private readonly Dictionary<string, Action<string>> _adCallbacks = new Dictionary<string, Action<string>>();
		private Action _onPause;
		private Action _onResume;

		internal static RetiPieCallbackRelay Instance
		{
			get
			{
				if (_instance != null) return _instance;
				var go = new GameObject(RelayObjectName);
				DontDestroyOnLoad(go);
				_instance = go.AddComponent<RetiPieCallbackRelay>();
				return _instance;
			}
		}

		internal void RegisterAdCallback(string requestId, Action<string> handler)
		{
			_adCallbacks[requestId] = handler;
		}

		internal void SubscribeGameLifecycle(Action onPause, Action onResume)
		{
			_onPause = onPause;
			_onResume = onResume;
		}

		/// <summary>Invoked by SendMessage from JSLib for ad results.</summary>
		public void OnAdResult(string payload)
		{
			// Payload format: "<requestId>|<field1>|<field2>|<errorCode?>"
			if (string.IsNullOrEmpty(payload)) return;
			var pipeIdx = payload.IndexOf('|');
			if (pipeIdx < 0) return;
			var requestId = payload.Substring(0, pipeIdx);
			if (_adCallbacks.TryGetValue(requestId, out var handler))
			{
				_adCallbacks.Remove(requestId);
				handler(payload.Substring(pipeIdx + 1));
			}
		}

		/// <summary>Invoked by SendMessage from JSLib for game.onPause.</summary>
		public void OnGamePause(string _) => _onPause?.Invoke();

		/// <summary>Invoked by SendMessage from JSLib for game.onResume.</summary>
		public void OnGameResume(string _) => _onResume?.Invoke();

		internal string GameObjectName => RelayObjectName;
	}
}
