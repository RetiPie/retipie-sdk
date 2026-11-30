extends RefCounted
##
## RetiPie.game — game-driven pause/resume.
##
## Platform-initiated pauses (swipe, backgrounding) are transparent — timers
## and audio are frozen automatically but `paused`/`resumed` signals here do
## NOT fire. Use Godot's built-in notifications (NOTIFICATION_APPLICATION_PAUSED)
## if you need a general visibility signal.
##

signal paused
signal resumed

# JavaScriptBridge only calls a callback while its reference is alive; keep them for
# the lifetime of this object, or pause/resume events silently stop arriving.
var _pause_callback
var _resume_callback

func _init() -> void:
	if _js_available():
		var js = Engine.get_singleton("JavaScriptBridge")
		var window = js.get_interface("window")
		_pause_callback = js.create_callback(func(_args): paused.emit())
		_resume_callback = js.create_callback(func(_args): resumed.emit())
		window.retipie.game.onPause(_pause_callback)
		window.retipie.game.onResume(_resume_callback)

## Pause the game with the same freeze RetiPie uses. On the Web this also stops
## Godot's main loop: _process, input and UI don't run until resume() is called
## from outside Godot. For an in-game pause menu, use get_tree().paused instead.
func pause() -> void:
	if not _js_available():
		return
	Engine.get_singleton("JavaScriptBridge").get_interface("window").retipie.game.pause()

## Resume the game.
func resume() -> void:
	if not _js_available():
		return
	Engine.get_singleton("JavaScriptBridge").get_interface("window").retipie.game.resume()

## Declare the default all-time leaderboard. Call once when your game starts.
func configure_default_leaderboard() -> void:
	if not _js_available():
		return
	var config := JavaScriptBridge.create_object("Object")
	var leaderboards := JavaScriptBridge.create_object("Object")
	var default_board := JavaScriptBridge.create_object("Object")
	default_board.order = "desc"
	default_board.unit = "points"
	default_board.precision = 0
	leaderboards.default = default_board
	config.leaderboards = leaderboards
	Engine.get_singleton("JavaScriptBridge").get_interface("window").retipie.game.configure(config)

func _js_available() -> bool:
	if not OS.has_feature("web"):
		return false
	if not Engine.has_singleton("JavaScriptBridge"):
		return false
	var js = Engine.get_singleton("JavaScriptBridge")
	var window = js.get_interface("window")
	return window != null and window.retipie != null
