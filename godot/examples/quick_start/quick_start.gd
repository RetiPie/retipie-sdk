extends Node

func _ready() -> void:
	RetiPie.game.configure_default_leaderboard()
	RetiPie.analytics.loading_progress(100)
	RetiPie.analytics.gameplay_start()
	RetiPie.game.paused.connect(_on_paused)
	RetiPie.game.resumed.connect(_on_resumed)
	RetiPie.ads.ad_ready_changed.connect(_on_ad_ready_changed)

func _on_revive_pressed() -> void:
	if not RetiPie.ads.is_available():
		print("No ad available — show restart screen")
		return
	var result = await RetiPie.ads.show_rewarded("revive")
	if result.reward_granted:
		print("Player watched — respawn")
	else:
		print("Not granted: %s" % result.error_code)

func _on_run_ended(final_score: int) -> void:
	RetiPie.leaderboards.submit_score(final_score)
	RetiPie.analytics.gameplay_stop()

func _on_paused() -> void:
	print("game paused by player")

func _on_resumed() -> void:
	print("game resumed by player")

func _on_ad_ready_changed(available: bool) -> void:
	$ReviveButton.disabled = not available
