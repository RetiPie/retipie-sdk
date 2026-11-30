extends RefCounted
##
## RetiPie.ads — rewarded and interstitial only. Banner APIs are not supported
## by design; the platform renders ads natively outside the game view.
##

signal ad_ready_changed(available: bool)
signal consent_changed(has_consent: bool)

# JavaScriptBridge only calls a callback while its reference is alive; keep them for
# the lifetime of this object, or ad-ready and consent events silently stop arriving.
var _ad_ready_callback
var _consent_callback

func _init() -> void:
	if _js_available():
		var js = Engine.get_singleton("JavaScriptBridge")
		var window = js.get_interface("window")
		_ad_ready_callback = js.create_callback(_on_ad_ready)
		_consent_callback = js.create_callback(_on_consent_changed)
		window.retipie.ads.onAdReady(_ad_ready_callback)
		window.retipie.ads.onConsentChanged(_consent_callback)

## Show a rewarded ad. Returns a dictionary:
##   {"completed": bool, "reward_granted": bool, "error_code": String}
func show_rewarded(placement: String = "") -> Dictionary:
	if not _js_available():
		return {"completed": false, "reward_granted": false, "error_code": "not_available"}
	var js = Engine.get_singleton("JavaScriptBridge")
	var window = js.get_interface("window")
	var opts := JavaScriptBridge.create_object("Object")
	if placement != "":
		opts.placement = placement
	var promise = window.retipie.ads.showRewarded(opts)
	var result = await _await_js_promise(promise)
	return {
		"completed": bool(result.completed) if result else false,
		"reward_granted": bool(result.rewardGranted) if result else false,
		"error_code": String(result.errorCode) if result and result.errorCode != null else "",
	}

## Show an interstitial ad. Returns a dictionary:
##   {"completed": bool, "error_code": String}
func show_interstitial(placement: String = "") -> Dictionary:
	if not _js_available():
		return {"completed": false, "error_code": "not_available"}
	var js = Engine.get_singleton("JavaScriptBridge")
	var window = js.get_interface("window")
	var opts := JavaScriptBridge.create_object("Object")
	if placement != "":
		opts.placement = placement
	var promise = window.retipie.ads.showInterstitial(opts)
	var result = await _await_js_promise(promise)
	return {
		"completed": bool(result.completed) if result else false,
		"error_code": String(result.errorCode) if result and result.errorCode != null else "",
	}

func is_available() -> bool:
	if not _js_available():
		return false
	var js = Engine.get_singleton("JavaScriptBridge")
	return bool(js.get_interface("window").retipie.ads.isAvailable())

func has_consent() -> bool:
	if not _js_available():
		return false
	var js = Engine.get_singleton("JavaScriptBridge")
	return bool(js.get_interface("window").retipie.ads.hasConsent())

# ----- internal -----

func _js_available() -> bool:
	if not OS.has_feature("web"):
		return false
	if not Engine.has_singleton("JavaScriptBridge"):
		return false
	var js = Engine.get_singleton("JavaScriptBridge")
	var window = js.get_interface("window")
	return window != null and window.retipie != null

func _await_js_promise(promise):
	var js = Engine.get_singleton("JavaScriptBridge")
	var resolved := [null]
	var done := [false]
	var resolve_cb = js.create_callback(func(args):
		resolved[0] = args[0] if args.size() > 0 else null
		done[0] = true
	)
	var reject_cb = js.create_callback(func(_args):
		resolved[0] = null
		done[0] = true
	)
	promise.then(resolve_cb).catch(reject_cb)
	while not done[0]:
		await Engine.get_main_loop().process_frame
	return resolved[0]

func _on_ad_ready(args) -> void:
	if args.size() > 0:
		ad_ready_changed.emit(bool(args[0]))

func _on_consent_changed(args) -> void:
	if args.size() > 0:
		consent_changed.emit(bool(args[0]))
