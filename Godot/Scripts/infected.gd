extends CharacterBody3D

@export var detection_range: float = 12.0
@export var move_speed: float = 1.35
var player: Node3D
var alert_sent := false

func _ready() -> void:
	add_to_group("infected")

func _physics_process(delta: float) -> void:
	if player == null or not is_instance_valid(player):
		var players := get_tree().get_nodes_in_group("player")
		if players.size() > 0:
			player = players[0]
		else:
			return

	var offset: Vector3 = player.global_position - global_position
	offset.y = 0.0
	var distance := offset.length()
	if distance <= detection_range:
		var direction := offset.normalized()
		velocity.x = direction.x * move_speed
		velocity.z = direction.z * move_speed
		if direction.length() > 0.1:
			look_at(Vector3(player.global_position.x, global_position.y, player.global_position.z), Vector3.UP)
		if distance < 4.0 and not alert_sent:
			alert_sent = true
			get_tree().call_group("game_hud", "show_message", "Bir enfekte yaklaşıyor. Koridorun diğer ucuna ilerle!")
	else:
		velocity.x = move_toward(velocity.x, 0.0, move_speed * delta)
		velocity.z = move_toward(velocity.z, 0.0, move_speed * delta)

	if not is_on_floor():
		velocity.y -= 9.8 * delta
	else:
		velocity.y = 0.0
	move_and_slide()
