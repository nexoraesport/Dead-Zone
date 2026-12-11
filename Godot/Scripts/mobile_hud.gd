extends CanvasLayer

var objective_label: Label
var message_label: Label
var player: Node

func _ready() -> void:
	add_to_group("game_hud")
	_build_ui()

func _build_ui() -> void:
	var root := Control.new()
	root.name = "HUDRoot"
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	root.mouse_filter = Control.MOUSE_FILTER_PASS
	add_child(root)

	objective_label = Label.new()
	objective_label.text = "GÖREV  •  Hastane kayıt odasını bul."
	objective_label.position = Vector2(22, 22)
	objective_label.size = Vector2(620, 54)
	objective_label.add_theme_font_size_override("font_size", 22)
	objective_label.add_theme_color_override("font_color", Color(0.88, 0.93, 0.92))
	root.add_child(objective_label)

	message_label = Label.new()
	message_label.text = "RADYO: ...Elias, beni duyabiliyor musun?"
	message_label.position = Vector2(22, 88)
	message_label.size = Vector2(700, 76)
	message_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	message_label.add_theme_font_size_override("font_size", 18)
	message_label.add_theme_color_override("font_color", Color(0.72, 0.83, 0.82))
	root.add_child(message_label)

	var interact_button := Button.new()
	interact_button.text = "ETKİLEŞİM"
	interact_button.position = Vector2(-190, -112)
	interact_button.set_anchors_and_offsets_preset(Control.PRESET_BOTTOM_RIGHT)
	interact_button.offset_left = -220
	interact_button.offset_top = -112
	interact_button.offset_right = -24
	interact_button.offset_bottom = -34
	interact_button.custom_minimum_size = Vector2(196, 78)
	interact_button.add_theme_font_size_override("font_size", 20)
	interact_button.pressed.connect(_on_interact)
	root.add_child(interact_button)

	var hint := Label.new()
	hint.text = "SOL: HAREKET     SAĞ: BAKIŞ"
	hint.set_anchors_and_offsets_preset(Control.PRESET_BOTTOM_LEFT)
	hint.position = Vector2(22, -42)
	hint.add_theme_font_size_override("font_size", 14)
	hint.add_theme_color_override("font_color", Color(0.72, 0.78, 0.78, 0.8))
	root.add_child(hint)

func _on_interact() -> void:
	if player == null:
		var players := get_tree().get_nodes_in_group("player")
		if players.size() > 0:
			player = players[0]
	if player and player.has_method("try_interact"):
		player.try_interact()

func set_objective(value: String) -> void:
	if objective_label:
		objective_label.text = "GÖREV  •  " + value

func show_message(value: String) -> void:
	if message_label:
		message_label.text = value
