# RetiPie SDK: instructions for AI coding agents

Use this file when you add RetiPie support to a game or prepare a game for upload to RetiPie. It covers HTML5/JavaScript, Unity and Godot. Read all of it before you change code: section 5 lists mistakes that break games.

## 1. How RetiPie runs a game

- RetiPie is a mobile app with a vertical swipe feed of HTML5 games. Developers upload a web build in RetiPie Slice (https://slice.retipie.com): a ZIP with `index.html`, or a single HTML file.
- Each game is served from its own origin. In the app it runs as a top-level page in a WebView; in the Slice preview it runs in a sandboxed iframe.
- RetiPie inserts its runtime as the first script in `<head>`. The runtime creates `window.retipie` (version `1.0.0`) before any game script runs. Don't bundle, copy, load or define it.
- The Unity and Godot packages in this repository are thin wrappers that call `window.retipie`. HTML5 games call it directly.
- Outside RetiPie (a local browser, the Unity Editor, the Godot editor, desktop or mobile exports), `window.retipie` is `undefined`. The wrappers then do nothing and return defaults. Keep the calls in the code; no stubs, mocks or build flags are needed.

## 2. Lifecycle

1. **Page load.** The runtime installs `window.retipie`, and the game starts frozen: `requestAnimationFrame` callbacks, `setTimeout`, `setInterval`, CSS animations and Web Audio wait. Top-level script code, DOM events, `fetch` and promises run normally, so assets keep loading.
2. **Startup.** The game declares its leaderboard and can report loading progress.
3. **Play.** When the game is on screen and the player can play, RetiPie unfreezes it. Unity and Godot run their main loop on `requestAnimationFrame`, so engine frames start only now.
4. **Each run.** Call gameplay start when a run begins. When it ends, submit the score, then call gameplay stop. When the player chooses to play again, call gameplay restart, then gameplay start.
5. **Platform pauses.** RetiPie freezes the game again whenever the player swipes away, the app goes to the background, an ad shows or RetiPie shows something over the game, and unfreezes it afterwards. This is automatic and no SDK callback fires. `document.hidden` turns `true` and a `visibilitychange` event fires each time; use that only if the game must save state.

## 3. Install and integrate

### HTML5 / JavaScript

Nothing to install. Read `window.retipie` once and guard every call with `?.`:

```js
const rp = window.retipie; // undefined outside RetiPie: every rp?.… call is then skipped

// 1. At startup: declare the leaderboard.
rp?.game.configure({
  leaderboards: { default: { order: 'desc', unit: 'points', precision: 0 } },
});

// 2. While loading: report 0–100, and report 100 when the game can be played.
async function loadAssets(urls) {
  let loaded = 0;
  rp?.analytics.loadingProgress(0);
  await Promise.all(
    urls.map(async (url) => {
      await (await fetch(url)).arrayBuffer(); // your own loader
      loaded += 1;
      rp?.analytics.loadingProgress((loaded / urls.length) * 100);
    }),
  );
  rp?.analytics.loadingProgress(100);
}

// 3. Runs.
function startRun() {
  rp?.analytics.gameplayStart();
}
function endRun(score) {
  rp?.leaderboards.submitScore(Math.floor(score));
  rp?.analytics.gameplayStop();
}
function playAgain() {
  rp?.analytics.gameplayRestart();
  startRun();
}

// 4. Your own pause menu: an HTML overlay, because input events still arrive while frozen.
const pauseMenu = document.getElementById('pause-menu');
document.getElementById('resume-button').addEventListener('click', () => {
  pauseMenu.hidden = true;
  rp?.game.resume();
});
function openPauseMenu() {
  pauseMenu.hidden = false;
  rp?.game.pause();
}
```

TypeScript: copy `types/retipie.d.ts` into a folder your `tsconfig.json` includes. It types `window.retipie` as `RetiPieSdk | undefined`, so the code above type-checks under `strict`.

### Unity (2022.3 or newer, Web/WebGL build target)

1. Add the package to `Packages/manifest.json` under `dependencies`:

   ```json
   "com.retipie.sdk": "https://github.com/RetiPie/retipie-sdk.git?path=unity#v1.0.0"
   ```

   In the Editor, the same is **Window → Package Manager → + → Install package from git URL**. Git 2.14 or newer must be installed. Without Git, import `RetiPie-SDK-1.0.0.unitypackage` from https://github.com/RetiPie/retipie-sdk/releases.
2. Add `using RetiPie;` to scripts that call the SDK. Package Manager → RetiPie SDK → Samples → **QuickStart** has another example.
3. Minimal integration. Attach it to a GameObject in the first scene, and call `EndRun`, `PlayAgain` and `SetMenuPaused` from your game code:

```csharp
using RetiPie;
using UnityEngine;

public class RetiPieIntegration : MonoBehaviour
{
    void Start()
    {
        RetiPieGame.ConfigureDefaultLeaderboard(); // once, at startup
        RetiPieAnalytics.LoadingProgress(100);    // the game can be played
        StartRun();
    }

    public void StartRun() => RetiPieAnalytics.GameplayStart();

    public void EndRun(int score)
    {
        RetiPieLeaderboards.SubmitScore(score);
        RetiPieAnalytics.GameplayStop();
    }

    public void PlayAgain()
    {
        RetiPieAnalytics.GameplayRestart();
        StartRun();
    }

    // In-game pause menu: pause with Unity. RetiPieGame.Pause() would stop Unity's loop too.
    public void SetMenuPaused(bool paused) => Time.timeScale = paused ? 0f : 1f;
}
```

### Godot (4.3 or newer, Web export)

1. Download `retipie-godot-1.0.0.zip` from https://github.com/RetiPie/retipie-sdk/releases and copy its `addons/retipie` folder into the project, so the plugin is at `res://addons/retipie/`. The same files are in this repository under `godot/addons/retipie/`.
2. Enable the plugin: **Project → Project Settings → Plugins → RetiPie SDK**. This adds the `RetiPie` autoload. If you can't use the editor, add these sections to `project.godot` instead. If a section already exists, add the line to it:

   ```ini
   [autoload]

   RetiPie="*res://addons/retipie/retipie_autoload.gd"

   [editor_plugins]

   enabled=PackedStringArray("res://addons/retipie/plugin.cfg")
   ```

3. Minimal integration. Attach it to a node in the main scene. For a pause menu, set the menu node's **Process → Mode** to **When Paused**, so it keeps working while the tree is paused:

```gdscript
extends Node

func _ready() -> void:
	RetiPie.game.configure_default_leaderboard()  # once, at startup
	RetiPie.analytics.loading_progress(100)        # the game can be played
	start_run()

func start_run() -> void:
	RetiPie.analytics.gameplay_start()

func end_run(score: int) -> void:
	RetiPie.leaderboards.submit_score(score)
	RetiPie.analytics.gameplay_stop()

func play_again() -> void:
	RetiPie.analytics.gameplay_restart()
	start_run()

# In-game pause menu: pause with Godot. RetiPie.game.pause() would stop Godot's loop too.
func set_menu_paused(paused: bool) -> void:
	get_tree().paused = paused
```

Another example: `godot/examples/quick_start/quick_start.gd`.

## 4. API reference

JavaScript names are on `window.retipie`. Unity classes are in the `RetiPie` namespace. Godot members are on the `RetiPie` autoload.

### Game

| JavaScript | Unity (C#) | Godot (GDScript) | When |
| --- | --- | --- | --- |
| `game.configure({ leaderboards: { default: { order: 'desc', unit: 'points', precision: 0 } } })` | `RetiPieGame.ConfigureDefaultLeaderboard()` | `RetiPie.game.configure_default_leaderboard()` | Once at startup, if the game has a score. This is the only shape; other values are ignored. |
| `game.pause()`, `game.resume()` | `RetiPieGame.Pause()`, `RetiPieGame.Resume()` | `RetiPie.game.pause()`, `RetiPie.game.resume()` | The game's own pause. See the rules in section 5 before using it. |
| `game.onPause(fn)`, `game.onResume(fn)`: each returns an unsubscribe function | `RetiPieGame.Subscribe(Action onPause, Action onResume)`: call once, no unsubscribe | signals `RetiPie.game.paused`, `RetiPie.game.resumed` | Fire only for the game's own `pause()` and `resume()`, never for platform pauses. |

### Analytics

| JavaScript | Unity (C#) | Godot (GDScript) | When |
| --- | --- | --- | --- |
| `analytics.loadingProgress(percent: number)` | `RetiPieAnalytics.LoadingProgress(int percent)` | `RetiPie.analytics.loading_progress(percent: float)` | While loading. 0–100; values outside are clamped. |
| `analytics.gameplayStart()` | `RetiPieAnalytics.GameplayStart()` | `RetiPie.analytics.gameplay_start()` | A run begins. |
| `analytics.gameplayStop()` | `RetiPieAnalytics.GameplayStop()` | `RetiPie.analytics.gameplay_stop()` | A run ends, after the score. |
| `analytics.gameplayRestart()` | `RetiPieAnalytics.GameplayRestart()` | `RetiPie.analytics.gameplay_restart()` | The player chooses to play again. Then call gameplay start. |
| `analytics.trackEvent(name: string, data?: Record<string, string \| number \| boolean \| null>)` | `RetiPieAnalytics.TrackEvent(string name, Dictionary<string, object> data = null)` | `RetiPie.analytics.track_event(name: String, data: Dictionary = {})` | Your own events. Limits in section 5. |

### Leaderboards

| JavaScript | Unity (C#) | Godot (GDScript) | When |
| --- | --- | --- | --- |
| `leaderboards.submitScore(score: number)` | `RetiPieLeaderboards.SubmitScore(int score)` | `RetiPie.leaderboards.submit_score(score: float)` | Once per finished run, before gameplay stop. |

### Ads (not live yet)

RetiPie doesn't show ads yet. Today `isAvailable()` returns `false`, and in the app show calls finish at once with `completed: false` and the error code `capability_disabled`. The wrappers return `not_available` outside RetiPie.

| JavaScript | Unity (C#) | Godot (GDScript) |
| --- | --- | --- |
| `ads.isAvailable(): boolean` | `RetiPieAds.IsAvailable()` | `RetiPie.ads.is_available()` |
| `ads.hasConsent(): boolean` | `RetiPieAds.HasConsent()` | `RetiPie.ads.has_consent()` |
| `ads.onAdReady((available) => …)`, `ads.onConsentChanged((hasConsent) => …)`: each returns an unsubscribe function | none: check `IsAvailable()` when you show the button | signals `RetiPie.ads.ad_ready_changed(available)`, `RetiPie.ads.consent_changed(has_consent)` |
| `await ads.showRewarded({ placement })` → `{ completed, rewardGranted, errorCode }` | `await RetiPieAds.ShowRewarded(placement)` → `RewardResult` with `Completed`, `RewardGranted`, `ErrorCode` | `await RetiPie.ads.show_rewarded(placement)` → `{ "completed", "reward_granted", "error_code" }` |
| `await ads.showInterstitial({ placement })` → `{ completed, errorCode }` | `await RetiPieAds.ShowInterstitial(placement)` → `ShowResult` with `Completed`, `ErrorCode` | `await RetiPie.ads.show_interstitial(placement)` → `{ "completed", "error_code" }` |

- `placement` is optional, at most 128 characters.
- Error codes: `consent_missing`, `rate_limited`, `self_play`, `capability_disabled`, `load_timeout`, `show_timeout`, `load_failed`, `dismissed`, `network_error`, `not_available`.
- In JavaScript the show promise rejects with `Error('show_timeout')` if RetiPie doesn't answer within 75 seconds; wrap the call in `try`/`catch`. The Unity wrapper returns `show_timeout` instead. The Godot wrapper returns an empty error code.

### Detect RetiPie

JavaScript: `window.retipie !== undefined`; `window.retipie.version` is `'1.0.0'`. Unity: `RetiPieAds.IsBridgeReady()`. Godot: `RetiPie.is_bridge_ready()`.

## 5. Rules

**Runtime**

- Never assign, define, wrap or mock `window.retipie`, and never post `retipie:` messages yourself. Upload checks flag code that tries to replace the runtime.
- Don't handle platform pauses. The freeze in section 2 is automatic and the pause callbacks don't fire for it.
- HTML `<audio>` and `<video>` elements, CSS transitions, `Date.now()` and `performance.now()` are not frozen. Pause media elements on `visibilitychange` when `document.hidden` is `true`.

**The game's own pause**

- `pause()` applies the same freeze as a platform pause, until `resume()`.
- HTML5: show the pause menu as an HTML element (or draw it before calling `pause()`), and call `resume()` from a DOM event listener such as `click` or `keydown`. `requestAnimationFrame` and timers don't run while paused.
- Unity and Godot: don't call `Pause()` / `pause()` from an in-game pause menu. It stops the engine's main loop: `Update` / `_process`, input and UI stop, so the menu can't close and the game stays frozen. Pause with the engine instead: `Time.timeScale = 0` in Unity, `get_tree().paused = true` in Godot.

**Loading**

- Loading progress is optional. Once the game reports any progress, report 100 when it can be played.
- If the first report arrives before the page finishes loading, RetiPie keeps its loading screen up until it receives 100.
- While the player waits, the load fails if neither the page nor your progress moves for 30 seconds, or after 3 minutes in total. Report progress steadily during long loads.
- An uncaught error or unhandled promise rejection before the game finishes loading counts as a failed load, and the player sees an error. Catch errors in loading code. After loading, errors are only reported.

**Runs and scores**

- Scores are whole numbers above 0, up to 1,000,000,000, and higher is better. There is one leaderboard per game. Zero and negative scores are ignored.
- Submit one score per finished run, at the end of the run. RetiPie keeps scores only while the player is playing the game in the app. The Slice preview doesn't save scores.
- Call gameplay restart only when the player chooses to play again. Never call it for the first start, an automatic reload or error recovery.

**Messages**

- Custom events: the name is 1–128 characters. Data is a flat object with at most 32 keys, each key at most 128 characters, and each value a string (at most 1,024 characters), a finite number, a boolean or `null`. Events that break these limits are dropped. Events are accepted but not shown to developers yet.
- Each SDK call sends one message. Send at most 60 messages per second; RetiPie drops the rest. Never call the SDK every frame.

**Ads**

- The game must work fully without ads. Never block progress behind an ad.
- Show an ad button only while `isAvailable()` is `true`.
- RetiPie freezes the game while an ad is on screen and unfreezes it afterwards.

## 6. Build requirements

- **Self-contained.** Load every file from the build with relative paths. `fetch` and XHR to files in the build work; requests to any other server are blocked.
- **Blocked at runtime:**
  - scripts, fonts, images and styles from other servers;
  - iframes;
  - Web Workers, Service Workers, `SharedArrayBuffer` and threads;
  - scripts from `blob:` or `data:` URLs;
  - `eval` and `new Function`;
  - camera, microphone, location, payments, screen capture, USB, serial, Bluetooth;
  - form submission.
- **Works:** WebAssembly (single-threaded), `localStorage`, IndexedDB.
- **No third-party ad, analytics or payment SDKs.** Uploads that contain known ad or tracking scripts are rejected.
- **Screen.** The game runs in the phone's game area, about 360–450 × 560–860 CSS pixels in portrait. Fill the viewport and adapt to its size.
- **Unity:**
  - Build for Web (WebGL).
  - In **Player Settings → Publishing Settings**, use Brotli, Gzip or Disabled compression, turn **Decompression Fallback** off and turn **Native C/C++ Multithreading** off.
  - New Unity projects can include Unity Analytics (`com.unity.analytics`, `com.unity.services.analytics`) and In-App Purchasing (`com.unity.purchasing`). Remove them, and Unity Ads (`com.unity.ads`), in Package Manager. They try to reach Unity's servers, which RetiPie blocks. Use the RetiPie analytics calls instead.
- **Godot:** use the Web export preset with **Thread Support** turned off, and export with the file name `index.html`.
- **Packaging:**
  - A single HTML file can be up to 5 MB with everything inlined.
  - Otherwise, ZIP the build output with `index.html` at the root, or inside one root folder.
  - ZIP limits: 500 MB per ZIP, 1,000 files, 200 MB per file, 500 MB extracted, paths up to 240 characters.
  - Executables and nested archives are rejected.

## 7. Checklist before upload

- [ ] `window.retipie` is only read, never defined, and every JavaScript call is guarded.
- [ ] The leaderboard is declared once at startup, if the game has a score.
- [ ] If the game reports loading progress, it reports 100 when the game can be played.
- [ ] Gameplay start, score, gameplay stop and gameplay restart are called at the moments in section 2.
- [ ] No SDK call runs every frame.
- [ ] Unity and Godot: in-game pause menus use the engine's pause, not `Pause()` / `pause()`.
- [ ] The build has no URLs to other servers, no `eval` or `new Function`, no workers, no iframes and no third-party SDKs.
- [ ] Unity: Player Settings as in section 6; Analytics, Ads and In-App Purchasing packages removed.
- [ ] Godot: Thread Support off; exported as `index.html`.
- [ ] The build runs from a local web server with no errors in the browser console.
- [ ] The ZIP has `index.html` at the root or in one root folder, within the limits.
- [ ] After the upload in RetiPie Slice, the game is tested in the device preview before it's submitted for review.

## 8. Links

- SDK overview: https://docs.retipie.com/sdk
- Game lifecycle: https://docs.retipie.com/sdk/game-lifecycle
- Leaderboards: https://docs.retipie.com/sdk/leaderboards
- Analytics: https://docs.retipie.com/sdk/analytics
- Game requirements: https://docs.retipie.com/requirements
- Uploading: https://docs.retipie.com/uploading
- Unity export: https://docs.retipie.com/guides/unity-webgl-export
- Godot export: https://docs.retipie.com/guides/godot-html5-export
- Types: `types/retipie.d.ts` · Changes: `CHANGELOG.md`
