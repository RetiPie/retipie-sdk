extends RefCounted
##
## RetiPie.analytics — fire-and-forget analytics events.
##

## Record a custom event.
## `data` values must be primitives (String, int, float, bool, null).
func track_event(name: String, data: Dictionary = {}) -> void:
	if not _js_available() or name == "":
		return
	var retipie = _retipie()
	if data.is_empty():
		retipie.analytics.trackEvent(name)
	else:
		var payload := JavaScriptBridge.create_object("Object")
		for key in data.keys():
			payload[key] = data[key]
		retipie.analytics.trackEvent(name, payload)

func loading_progress(percent: float) -> void:
	if not _js_available():
		return
	var clamped := clampf(percent, 0.0, 100.0)
	_retipie().analytics.loadingProgress(clamped)

func gameplay_start() -> void:
	if not _js_available():
		return
	_retipie().analytics.gameplayStart()

## Call once when the player deliberately starts another run.
## Do not call for first starts, automatic reloads, or error recovery.
func gameplay_restart() -> void:
	if not _js_available():
		return
	_retipie().analytics.gameplayRestart()

func gameplay_stop() -> void:
	if not _js_available():
		return
	_retipie().analytics.gameplayStop()

func _js_available() -> bool:
	if not OS.has_feature("web"):
		return false
	if not Engine.has_singleton("JavaScriptBridge"):
		return false
	var js = Engine.get_singleton("JavaScriptBridge")
	var window = js.get_interface("window")
	return window != null and window.retipie != null

func _retipie():
	return Engine.get_singleton("JavaScriptBridge").get_interface("window").retipie
