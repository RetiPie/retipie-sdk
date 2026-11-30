extends Node
##
## RetiPie autoload — exposes `RetiPie.ads`, `RetiPie.game`,
## `RetiPie.leaderboards`, and `RetiPie.analytics` globally.
## Only functional on the Web export; no-op on desktop/mobile exports.
##

var ads: RefCounted
var game: RefCounted
var leaderboards: RefCounted
var analytics: RefCounted

func _ready() -> void:
	var Ads := preload("res://addons/retipie/retipie_ads.gd")
	var Game := preload("res://addons/retipie/retipie_game.gd")
	var Leaderboards := preload("res://addons/retipie/retipie_leaderboards.gd")
	var Analytics := preload("res://addons/retipie/retipie_analytics.gd")
	ads = Ads.new()
	game = Game.new()
	leaderboards = Leaderboards.new()
	analytics = Analytics.new()

## True when running on a Web export with window.retipie installed.
func is_bridge_ready() -> bool:
	if not OS.has_feature("web"):
		return false
	if not Engine.has_singleton("JavaScriptBridge"):
		return false
	var js := Engine.get_singleton("JavaScriptBridge")
	var window = js.get_interface("window")
	return window != null and window.retipie != null
