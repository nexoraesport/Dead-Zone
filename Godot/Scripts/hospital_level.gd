extends Node3D

const PLAYER_SCRIPT = preload("res://Scripts/player_controller.gd")
const INFECTED_SCRIPT = preload("res://Scripts/infected.gd")
const CLUE_SCRIPT = preload("res://Scripts/story_clue.gd")
const HUD_SCRIPT = preload("res://Scripts/mobile_hud.gd")

func _ready() -> void:
	_build_hospital()
	_spawn_player()
	_spawn_clue()
	_spawn_infected()
	_spawn_hud()

func _material(color: Color, roughness: float = 0.88) -> StandardMaterial3D:
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.roughness = roughness
	return material

func _box(parent: Node3D, node_name: String, size: Vector3, position: Vector3, material: Material, solid: bool = true) -> Node3D:
	var holder: Node3D
	if solid:
		var body := StaticBody3D.new()
		body.name = node_name
		var collision := CollisionShape3D.new()
		var shape := BoxShape3D.new()
		shape.size = size
		collision.shape = shape
		body.add_child(collision)
		holder = body
	else:
		holder = Node3D.new()
		holder.name = node_name
	var mesh_instance := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = size
	mesh_instance.mesh = mesh
	mesh_instance.material_override = material
	holder.add_child(mesh_instance)
	holder.position = position
	parent.add_child(holder)
	return holder

func _build_hospital() -> void:
	var concrete := _material(Color(0.27, 0.29, 0.29))
	var wall_mat := _material(Color(0.43, 0.44, 0.40))
	var ceiling_mat := _material(Color(0.19, 0.21, 0.21))
	var trim_mat := _material(Color(0.12, 0.15, 0.16))
	var floor_mat := _material(Color(0.24, 0.25, 0.23))
	_box(self, "CorridorFloor", Vector3(8.0, 0.35, 48.0), Vector3(0, -0.2, 0), floor_mat)
	_box(self, "LeftWall", Vector3(0.35, 3.8, 48.0), Vector3(-4.15, 1.7, 0), wall_mat)
	_box(self, "RightWall", Vector3(0.35, 3.8, 48.0), Vector3(4.15, 1.7, 0), wall_mat)
	_box(self, "Ceiling", Vector3(8.0, 0.3, 48.0), Vector3(0, 3.65, 0), ceiling_mat)
	_box(self, "FarWall", Vector3(8.0, 3.8, 0.35), Vector3(0, 1.7, -24), wall_mat)
	_box(self, "EntranceWall", Vector3(8.0, 3.8, 0.35), Vector3(0, 1.7, 24), wall_mat)

	# Repeating wall panels and ceiling fixtures make the corridor readable without heavy assets.
	for i in range(6):
		var z := 17.0 - float(i) * 6.8
		_box(self, "LeftWallPanel_%d" % i, Vector3(0.08, 1.25, 2.8), Vector3(-3.94, 1.55, z), trim_mat, false)
		_box(self, "RightWallPanel_%d" % i, Vector3(0.08, 1.25, 2.8), Vector3(3.94, 1.55, z - 2.8), trim_mat, false)
		var light := OmniLight3D.new()
		light.name = "CeilingLight_%d" % i
		light.position = Vector3(0, 3.15, z)
		light.light_color = Color(0.72, 0.82, 0.86)
		light.light_energy = 0.75 if i % 2 == 0 else 0.38
		light.omni_range = 8.0
		light.shadow_enabled = false
		add_child(light)

	# A small nurses' station creates a landmark before the first clue.
	_box(self, "NursesDesk", Vector3(2.4, 1.0, 0.8), Vector3(2.55, 0.5, 8.0), trim_mat)
	_box(self, "DeskTop", Vector3(2.55, 0.12, 0.9), Vector3(2.55, 1.05, 8.0), wall_mat, false)

	var world_environment := WorldEnvironment.new()
	var environment := Environment.new()
	environment.background_mode = Environment.BG_COLOR
	environment.background_color = Color(0.018, 0.024, 0.03)
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	environment.ambient_light_color = Color(0.18, 0.21, 0.23)
	environment.ambient_light_energy = 0.35
	environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	environment.fog_enabled = true
	environment.fog_light_color = Color(0.22, 0.25, 0.27)
	environment.fog_density = 0.012
	world_environment.environment = environment
	add_child(world_environment)

func _spawn_player() -> void:
	var player := CharacterBody3D.new()
	player.name = "Elias"
	player.set_script(PLAYER_SCRIPT)
	player.position = Vector3(0, 0.2, 17)
	player.add_to_group("player")
	add_child(player)

func _spawn_clue() -> void:
	var clue := StaticBody3D.new()
	clue.name = "EvacuationRecord"
	clue.set_script(CLUE_SCRIPT)
	clue.position = Vector3(-1.1, 0.65, -5.5)
	var collision := CollisionShape3D.new()
	var shape := BoxShape3D.new()
	shape.size = Vector3(0.65, 0.18, 0.48)
	collision.shape = shape
	clue.add_child(collision)
	var paper := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = Vector3(0.65, 0.08, 0.48)
	paper.mesh = mesh
	var paper_mat := _material(Color(0.72, 0.68, 0.53))
	paper.material_override = paper_mat
	clue.add_child(paper)
	clue.add_to_group("interactable")
	add_child(clue)

func _spawn_infected() -> void:
	var infected := CharacterBody3D.new()
	infected.name = "Drifter"
	infected.set_script(INFECTED_SCRIPT)
	infected.position = Vector3(1.2, 0.15, -16.0)
	var collision := CollisionShape3D.new()
	var shape := CapsuleShape3D.new()
	shape.radius = 0.42
	shape.height = 1.8
	collision.shape = shape
	infected.add_child(collision)
	var visual := MeshInstance3D.new()
	var capsule := CapsuleMesh.new()
	capsule.radius = 0.42
	capsule.height = 1.8
	visual.mesh = capsule
	var infected_mat := _material(Color(0.20, 0.25, 0.23))
	visual.material_override = infected_mat
	infected.add_child(visual)
	add_child(infected)

func _spawn_hud() -> void:
	var hud := CanvasLayer.new()
	hud.name = "MobileHUD"
	hud.set_script(HUD_SCRIPT)
	add_child(hud)
