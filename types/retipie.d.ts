// RetiPie SDK 1.0.0: types for window.retipie, which RetiPie adds to every game.
// Copy this file into your project's source folder. https://github.com/RetiPie/retipie-sdk
type AdErrorCode = 'consent_missing' | 'rate_limited' | 'self_play' | 'capability_disabled' | 'load_timeout' | 'show_timeout' | 'load_failed' | 'dismissed' | 'network_error' | 'not_available';
interface ShowRewardedOptions {
    placement?: string;
}
interface ShowInterstitialOptions {
    placement?: string;
}
interface RewardResult {
    completed: boolean;
    rewardGranted: boolean;
    errorCode: AdErrorCode | null;
}
interface ShowResult {
    completed: boolean;
    errorCode: AdErrorCode | null;
}
/** Analytics event payload (values must be JSON-serializable primitives). */
type AnalyticsPayload = Record<string, string | number | boolean | null>;
/** Unsubscribe function returned by all `on*` subscribers. */
type Unsubscribe = () => void;
interface LeaderboardDefinition {
    order: 'desc';
    unit: 'points';
    precision: 0;
}
interface RetiPieGameConfig {
    leaderboards?: {
        default: LeaderboardDefinition;
    };
}
/** Public SDK surface (what games see on `window.retipie`). */
interface RetiPieAdsApi {
    showRewarded(options?: ShowRewardedOptions): Promise<RewardResult>;
    showInterstitial(options?: ShowInterstitialOptions): Promise<ShowResult>;
    onAdReady(handler: (available: boolean) => void): Unsubscribe;
    onConsentChanged(handler: (hasConsent: boolean) => void): Unsubscribe;
    isAvailable(): boolean;
    hasConsent(): boolean;
}
interface RetiPieGameApi {
    configure(config: RetiPieGameConfig): void;
    pause(): void;
    resume(): void;
    onPause(handler: () => void): Unsubscribe;
    onResume(handler: () => void): Unsubscribe;
}
interface RetiPieAnalyticsApi {
    trackEvent(name: string, data?: AnalyticsPayload): void;
    loadingProgress(percent: number): void;
    /** Call only for a player-requested new round, never automatic crash recovery. */
    gameplayRestart(): void;
    gameplayStart(): void;
    gameplayStop(): void;
}
interface RetiPieLeaderboardsApi {
    submitScore(score: number): void;
}
interface RetiPieSdk {
    ads: RetiPieAdsApi;
    game: RetiPieGameApi;
    analytics: RetiPieAnalyticsApi;
    leaderboards: RetiPieLeaderboardsApi;
    version: string;
}

declare global {
    interface Window {
        /** Installed by RetiPie before game code runs; undefined outside RetiPie. */
        retipie?: RetiPieSdk;
    }
}

export type { AdErrorCode, AnalyticsPayload, LeaderboardDefinition, RetiPieAdsApi, RetiPieAnalyticsApi, RetiPieGameApi, RetiPieGameConfig, RetiPieLeaderboardsApi, RetiPieSdk, RewardResult, ShowInterstitialOptions, ShowResult, ShowRewardedOptions, Unsubscribe };
