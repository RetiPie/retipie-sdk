mergeInto(LibraryManager.library, {

	RetiPie_IsAvailable: function () {
		return (typeof window !== 'undefined' && window.retipie) ? 1 : 0;
	},

	RetiPie_AdsIsAvailable: function () {
		return (window.retipie && window.retipie.ads.isAvailable()) ? 1 : 0;
	},

	RetiPie_AdsHasConsent: function () {
		return (window.retipie && window.retipie.ads.hasConsent()) ? 1 : 0;
	},

	RetiPie_AdsShowRewarded: function (requestIdPtr, placementPtr, gameObjectNamePtr, methodNamePtr) {
		var requestId = UTF8ToString(requestIdPtr);
		var placement = UTF8ToString(placementPtr);
		var gameObjectName = UTF8ToString(gameObjectNamePtr);
		var methodName = UTF8ToString(methodNamePtr);
		if (!window.retipie) {
			SendMessage(gameObjectName, methodName, requestId + '|false|false|not_available');
			return;
		}
		var opts = placement ? { placement: placement } : {};
		window.retipie.ads.showRewarded(opts).then(function (r) {
			var code = r.errorCode || '';
			SendMessage(gameObjectName, methodName, requestId + '|' + (r.completed ? 'true' : 'false') + '|' + (r.rewardGranted ? 'true' : 'false') + '|' + code);
		}).catch(function () {
			SendMessage(gameObjectName, methodName, requestId + '|false|false|show_timeout');
		});
	},

	RetiPie_AdsShowInterstitial: function (requestIdPtr, placementPtr, gameObjectNamePtr, methodNamePtr) {
		var requestId = UTF8ToString(requestIdPtr);
		var placement = UTF8ToString(placementPtr);
		var gameObjectName = UTF8ToString(gameObjectNamePtr);
		var methodName = UTF8ToString(methodNamePtr);
		if (!window.retipie) {
			SendMessage(gameObjectName, methodName, requestId + '|false|not_available');
			return;
		}
		var opts = placement ? { placement: placement } : {};
		window.retipie.ads.showInterstitial(opts).then(function (r) {
			var code = r.errorCode || '';
			SendMessage(gameObjectName, methodName, requestId + '|' + (r.completed ? 'true' : 'false') + '|' + code);
		}).catch(function () {
			SendMessage(gameObjectName, methodName, requestId + '|false|show_timeout');
		});
	},

	RetiPie_GamePause: function () {
		if (window.retipie) window.retipie.game.pause();
	},

	RetiPie_GameResume: function () {
		if (window.retipie) window.retipie.game.resume();
	},

	RetiPie_GameConfigureDefaultLeaderboard: function () {
		if (!window.retipie) return;
		window.retipie.game.configure({
			leaderboards: {
				default: { order: 'desc', unit: 'points', precision: 0 }
			}
		});
	},

	RetiPie_GameSubscribe: function (gameObjectNamePtr, pauseMethodPtr, resumeMethodPtr) {
		if (!window.retipie) return;
		var goName = UTF8ToString(gameObjectNamePtr);
		var pauseMethod = UTF8ToString(pauseMethodPtr);
		var resumeMethod = UTF8ToString(resumeMethodPtr);
		window.retipie.game.onPause(function () { SendMessage(goName, pauseMethod, ''); });
		window.retipie.game.onResume(function () { SendMessage(goName, resumeMethod, ''); });
	},

	RetiPie_LeaderboardsSubmitScore: function (score) {
		if (window.retipie) window.retipie.leaderboards.submitScore(score);
	},

	RetiPie_AnalyticsTrackEvent: function (namePtr, dataJsonPtr) {
		if (!window.retipie) return;
		var name = UTF8ToString(namePtr);
		var dataJson = UTF8ToString(dataJsonPtr);
		var data;
		if (dataJson && dataJson.length > 0) {
			try { data = JSON.parse(dataJson); } catch (e) { data = undefined; }
		}
		window.retipie.analytics.trackEvent(name, data);
	},

	RetiPie_AnalyticsLoadingProgress: function (percent) {
		if (window.retipie) window.retipie.analytics.loadingProgress(percent);
	},

	RetiPie_AnalyticsGameplayStart: function () {
		if (window.retipie) window.retipie.analytics.gameplayStart();
	},

	RetiPie_AnalyticsGameplayRestart: function () {
		if (window.retipie) window.retipie.analytics.gameplayRestart();
	},

	RetiPie_AnalyticsGameplayStop: function () {
		if (window.retipie) window.retipie.analytics.gameplayStop();
	}

});
