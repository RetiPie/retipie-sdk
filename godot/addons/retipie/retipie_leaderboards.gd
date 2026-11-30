extends RefCounted
##
## RetiPie.leaderboards — submit player scores to platform leaderboards.
##

func submit_score(score: float) -> void:
	if not _js_available():
		return
	_retipie().leaderboards.submitScore(score)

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
