extends StaticBody3D

var discovered := false

func interact(_player: Node) -> void:
	if discovered:
		get_tree().call_group("game_hud", "show_message", "Tahliye kaydında başka bir ipucu yok.")
		return
	discovered = true
	get_tree().call_group("game_hud", "set_objective", "Jeneratör odasının kapısını bul.")
	get_tree().call_group("game_hud", "show_message", "TAHLİYE KAYDI: Acil servis boşaltılmadı. Kayıt, 47. günde yeniden düzenlenmiş.")
	print("Story clue discovered: Evacuation record")
