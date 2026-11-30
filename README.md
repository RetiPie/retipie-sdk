# RetiPie SDK

Engine packages for games published on [RetiPie](https://retipie.com), a mobile feed of HTML5 games.

RetiPie adds its runtime (`window.retipie`) to every game it serves, so plain HTML5 and JavaScript games need nothing installed. The packages in this repository wrap that runtime for Unity and Godot, and add TypeScript types.

**Using an AI coding agent?** Point it to [AGENTS.md](AGENTS.md). It has the full API, the lifecycle, a tested example for each engine, the rules and an upload checklist.

## Install

| Engine | How to install | Guide |
| --- | --- | --- |
| Unity 2022.3+ (Web/WebGL) | **Window → Package Manager → + → Install package from git URL**, then paste `https://github.com/RetiPie/retipie-sdk.git?path=unity#v1.0.0`. Git must be installed. No Git? Import `RetiPie-SDK-1.0.0.unitypackage` from [Releases](https://github.com/RetiPie/retipie-sdk/releases). | [Unity WebGL export](https://docs.retipie.com/guides/unity-webgl-export) |
| Godot 4.3+ (Web) | Download `retipie-godot-1.0.0.zip` from [Releases](https://github.com/RetiPie/retipie-sdk/releases), copy its `addons` folder into your project, then enable **RetiPie SDK** in **Project → Project Settings → Plugins**. | [Godot HTML5 export](https://docs.retipie.com/guides/godot-html5-export) |
| HTML5 / JavaScript | Nothing to install. For TypeScript, copy [`types/retipie.d.ts`](types/retipie.d.ts) into your project. | [SDK overview](https://docs.retipie.com/sdk) |

To update, change the version in the Git URL or download the newer release. Changes are listed in [CHANGELOG.md](CHANGELOG.md).

### Tested versions

Version 1.0.0 was tested with:

| Package | Tested with |
| --- | --- |
| Unity | 6000.6.2f1: install from the Git URL and from the `.unitypackage`, Web (WebGL) build |
| Godot | 4.3 and 4.7.2: Web export with Thread Support turned off |
| Browser | Chromium |

Other versions in the supported range should work, but weren't tested for this release.

## What the SDK does

- **Game lifecycle:** RetiPie pauses and resumes your game when the player swipes or leaves the app. You can also pause it yourself from a pause menu.
- **Leaderboards:** declare a leaderboard and submit the player's score.
- **Analytics:** report loading progress and when gameplay starts, stops, or restarts.
- **Ads:** RetiPie doesn't show ads yet. The ads calls are included so you can prepare your game now. Until ads launch, `isAvailable()` returns false and ad calls finish without showing an ad.

Calls do nothing outside RetiPie: in the Unity Editor, in Godot's editor, and in desktop or mobile exports. You can leave them in your code.

## Quick start

Declare the leaderboard at startup, then mark each run:

```csharp
// Unity (C#)
using RetiPie;

RetiPieGame.ConfigureDefaultLeaderboard(); // at startup
RetiPieAnalytics.GameplayStart();          // a run begins
RetiPieLeaderboards.SubmitScore(score);    // the run ends
RetiPieAnalytics.GameplayStop();
```

```gdscript
# Godot (GDScript)
RetiPie.game.configure_default_leaderboard()  # at startup
RetiPie.analytics.gameplay_start()            # a run begins
RetiPie.leaderboards.submit_score(score)      # the run ends
RetiPie.analytics.gameplay_stop()
```

```js
// JavaScript: window.retipie only exists inside RetiPie
const rp = window.retipie;
rp?.game.configure({ leaderboards: { default: { order: 'desc', unit: 'points', precision: 0 } } });
rp?.analytics.gameplayStart();
rp?.leaderboards.submitScore(score);
rp?.analytics.gameplayStop();
```

RetiPie pauses and resumes the game by itself, so there's nothing to add for that. Full integration, including loading progress, restarts and pause menus: [AGENTS.md](AGENTS.md) and the [RetiPie docs](https://docs.retipie.com/sdk).

## Versions

All packages share one version number and follow [Semantic Versioning](https://semver.org). Each release has a Git tag such as `v1.0.0`.

## About this repository

This repository is generated from RetiPie's internal source on every release, so pull requests can't be merged here. Report bugs and questions in [Issues](https://github.com/RetiPie/retipie-sdk/issues). Report security problems privately, as described in [SECURITY.md](SECURITY.md).

## License

[MIT](LICENSE)
