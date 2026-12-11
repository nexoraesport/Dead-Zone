extends CharacterBody3D

@export var move_speed: float = 3.25
@export var look_sensitivity: float = 0.004
@export var interaction_distance: float = 3.0

var gravity: float = 9.8
var camera: Camera3D
var touch_move := Vector2.ZERO
var left_finger := -1
var right_finger := -1
var left_origin := Vector2.ZERO
var right_look_delta := Vector2.ZERO

func _ready() -> void:
	var capsule := CollisionShape3D.new()
	var shape := CapsuleShape3D.new()
	shape.radius = 0.34
	shape.height = 1.8
	capsule.shape = shape
	capsule.position.y = 0.9
	add_child(capsule)

	camera = Camera3D.new()
	camera.name = "FirstPersonCamera"
	camera.position = Vector3(0, 1.58, 0)
	camera.current = true
	camera.fov = 78.0
	add_child(camera)

	if not OS.has_feature("android"):
		Input.mouse_mode = Input.MOUSE_MODE_CAPTURED

func _input(event: InputEvent) -> void:
	if event is InputEventMouseMotion and Input.mouse_mode == Input.MOUSE_MODE_CAPTURED:
		_apply_look(event.relative)
	elif event is InputEventScreenTouch:
		var width := get_viewport().get_visible_rect().size.x
		if event.pressed:
			if event.position.x < width * 0.46 and left_finger == -1:
				left_finger = event.index
				left_origin = event.position
				touch_move = Vector2.ZERO
			elif right_finger == -1:
				right_finger = event.index
		else:
			if event.index == left_finger:
				left_finger = -1
				touch_move = Vector2.ZERO
			if event.index == right_finger:
				right_finger = -1
	elif event is InputEventScreenDrag:
		if event.index == left_finger:
			touch_move = ((event.position - left_origin) / 82.0).limit_length(1.0)
		elif event.index == right_finger:
			_apply_look(event.relative)

func _apply_look(delta: Vector2) -> void:
	rotate_y(-delta.x * look_sensitivity)
	camera.rotate_x(-delta.y * look_sensitivity)
	camera.rotation.x = clampf(camera.rotation.x, deg_to_rad(-78.0), deg_to_rad(78.0))

func _keyboard_move() -> Vector2:
	var value := Vector2.ZERO
	if Input.is_key_pressed(KEY_A) or Input.is_key_pressed(KEY_LEFT):
		value.x -= 1.0
	if Input.is_key_pressed(KEY_D) or Input.is_key_pressed(KEY_RIGHT):
		value.x += 1.0
	if Input.is_key_pressed(KEY_W) or Input.is_key_pressed(KEY_UP):
		value.y -= 1.0
	if Input.is_key_pressed(KEY_S) or Input.is_key_pressed(KEY_DOWN):
		value.y += 1.0
	return value.limit_length(1.0)

func _physics_process(delta: float) -> void:
	var input_vector := _keyboard_move()
	if touch_move.length() > 0.08:
		input_vector = touch_move
	var direction := (transform.basis * Vector3(input_vector.x, 0, input_vector.y)).normalized()
	velocity.x = direction.x * move_speed
	velocity.z = direction.z * move_speed
	if not is_on_floor():
		velocity.y -= gravity * delta
	else:
		velocity.y = 0.0
	move_and_slide()

func try_interact() -> void:
	var origin := camera.global_position
	var destination := origin + (-camera.global_transform.basis.z * interaction_distance)
	var query := PhysicsRayQueryParameters3D.create(origin, destination)
	query.collide_with_areas = true
	var result := get_world_3d().direct_space_state.intersect_ray(query)
	if result and result.collider.is_in_group("interactable"):
		result.collider.interact(self)
	else:
		get_tree().call_group("game_hud", "show_message", "Burada etkileşime girilecek bir şey yok.")
