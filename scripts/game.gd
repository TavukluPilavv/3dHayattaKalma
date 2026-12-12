extends Node3D

const SLOT_COUNT := 15
const ITEMS := ["Odun", "Plastik", "Hurda", "Yiyecek", "Su"]
var inventory: Array[Dictionary] = []
var hunger := 100.0
var thirst := 100.0
var day_time := 0.25
var storm := true
var fishing_ready := false
var fishing_active := false
var fishing_timer := 0.0
var supply_timer := 0.0
var player: CharacterBody3D
var raft: Node3D
var camera: Camera3D
var sun: DirectionalLight3D
var ocean: MeshInstance3D
var hud: CanvasLayer
var status_label: Label
var inventory_panel: Panel
var inventory_label: Label
var move_vector := Vector2.ZERO
var joystick_origin := Vector2.ZERO
var joystick_id := -1
var intro_time := 0.0
var intro_done := false
var rng := RandomNumberGenerator.new()

func _ready() -> void:
	rng.randomize()
	for i in SLOT_COUNT:
		inventory.append({"item": "", "count": 0})
	_build_world()
	_build_player()
	_build_hud()
	_add_item("Su", 2)
	_add_item("Yiyecek", 1)
	status_label.text = "Fırtınalı denizde hayatta kal!"

func _build_world() -> void:
	var world_env := WorldEnvironment.new()
	var env := Environment.new()
	env.background_mode = Environment.BG_SKY
	var sky := Sky.new()
	var sky_mat := ProceduralSkyMaterial.new()
	sky_mat.sky_top_color = Color(0.025, 0.09, 0.17)
	sky_mat.sky_horizon_color = Color(0.17, 0.25, 0.3)
	sky.sky_material = sky_mat
	env.sky = sky
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	env.ambient_light_color = Color(0.38, 0.45, 0.52)
	env.ambient_light_energy = 0.65
	world_env.environment = env
	add_child(world_env)

	sun = DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-35, -25, 0)
	sun.light_energy = 0.65
	sun.shadow_enabled = true
	add_child(sun)

	ocean = MeshInstance3D.new()
	var plane := PlaneMesh.new()
	plane.size = Vector2(500, 500)
	ocean.mesh = plane
	ocean.position.y = -0.65
	var water := StandardMaterial3D.new()
	water.albedo_color = Color(0.015, 0.19, 0.27)
	water.metallic = 0.35
	water.roughness = 0.22
	water.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	water.albedo_color.a = 0.94
	water.cull_mode = BaseMaterial3D.CULL_DISABLED
	ocean.material_override = water
	add_child(ocean)

	raft = Node3D.new()
	raft.name = "PlayerRaft"
	add_child(raft)
	for x in 4:
		for z in 3:
			_add_box(raft, Vector3((x - 1.5) * 0.9, 0, (z - 1) * 0.9), Vector3(0.88, 0.22, 0.88), Color(0.31, 0.17, 0.08))
	for x in 4:
		_add_box(raft, Vector3((x - 1.5) * 0.9, -0.08, -1.48), Vector3(0.84, 0.28, 0.14), Color(0.2, 0.11, 0.06))
	_add_box(raft, Vector3(0, 0.16, 0.0), Vector3(0.16, 0.12, 0.16), Color(0.45, 0.28, 0.12))

	_build_sinking_ship()
	_build_storm()

func _build_sinking_ship() -> void:
	var ship := Node3D.new()
	ship.name = "SinkingShip"
	ship.position = Vector3(0, 1.2, 15)
	add_child(ship)
	_add_box(ship, Vector3.ZERO, Vector3(7, 1.2, 12), Color(0.12, 0.1, 0.08))
	_add_box(ship, Vector3(0, 0.85, -1), Vector3(5.7, 0.55, 6), Color(0.28, 0.18, 0.1))
	var mast := MeshInstance3D.new()
	var cylinder := CylinderMesh.new()
	cylinder.top_radius = 0.12
	cylinder.bottom_radius = 0.18
	cylinder.height = 5.0
	mast.mesh = cylinder
	mast.position = Vector3(0, 3.4, 0)
	mast.material_override = _mat(Color(0.12, 0.08, 0.045))
	ship.add_child(mast)
	var tween := create_tween()
	tween.tween_interval(1.0)
	tween.tween_property(ship, "position:y", -2.8, 6.0)
	tween.parallel().tween_property(ship, "rotation:z", deg_to_rad(13), 6.0)
	tween.tween_callback(func(): ship.queue_free())

func _build_storm() -> void:
	var rain := GPUParticles3D.new()
	rain.amount = 1400
	rain.lifetime = 1.4
	rain.position = Vector3(0, 7, 0)
	rain.visibility_aabb = AABB(Vector3(-28, -8, -28), Vector3(56, 20, 56))
	var process := ParticleProcessMaterial.new()
	process.direction = Vector3(0.1, -1, 0.05)
	process.initial_velocity_min = 17
	process.initial_velocity_max = 24
	process.gravity = Vector3(0, -4, 0)
	process.emission_shape = ParticleProcessMaterial.EMISSION_SHAPE_BOX
	process.emission_box_extents = Vector3(25, 8, 25)
	rain.process_material = process
	var drop := SphereMesh.new()
	drop.radius = 0.018
	drop.height = 0.12
	rain.draw_pass_1 = drop
	add_child(rain)
	rain.emitting = true

func _build_player() -> void:
	player = CharacterBody3D.new()
	player.name = "Survivor"
	player.position = Vector3(0, 1.0, 0)
	var capsule := CapsuleMesh.new()
	capsule.radius = 0.32
	capsule.height = 1.65
	var body := MeshInstance3D.new()
	body.mesh = capsule
	body.material_override = _mat(Color(0.18, 0.27, 0.32))
	body.position.y = 0.85
	player.add_child(body)
	var head := MeshInstance3D.new()
	var head_mesh := SphereMesh.new()
	head_mesh.radius = 0.23
	head.mesh = head_mesh
	head.material_override = _mat(Color(0.72, 0.52, 0.37))
	head.position.y = 1.82
	player.add_child(head)
	var collision := CollisionShape3D.new()
	var shape := CapsuleShape3D.new()
	shape.radius = 0.32
	shape.height = 1.65
	collision.shape = shape
	collision.position.y = 0.85
	player.add_child(collision)
	raft.add_child(player)
	camera = Camera3D.new()
	camera.position = Vector3(0, 5.5, -8.5)
	camera.rotation_degrees = Vector3(-25, 0, 0)
	camera.current = true
	player.add_child(camera)

func _build_hud() -> void:
	hud = CanvasLayer.new()
	add_child(hud)
	var root := Control.new()
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	hud.add_child(root)
	var title := _label(root, "3D HAYATTA KALMA", Vector2(22, 14), Vector2(340, 52), 25)
	title.add_theme_color_override("font_color", Color(0.9, 0.94, 1))
	status_label = _label(root, "Hazırlanıyor...", Vector2(22, 62), Vector2(530, 102), 18)
	_label(root, "AÇLIK", Vector2(22, 116), Vector2(105, 145), 15)
	_label(root, "SUSUZLUK", Vector2(22, 155), Vector2(130, 184), 15)
	var inv_button := _button(root, "ENVANTER", Vector2(-190, 20), Vector2(-20, 76))
	inv_button.set_anchors_preset(Control.PRESET_TOP_RIGHT)
	inv_button.pressed.connect(_toggle_inventory)
	var fish_button := _button(root, "OLTA AT", Vector2(-190, -160), Vector2(-20, -95))
	fish_button.set_anchors_preset(Control.PRESET_BOTTOM_RIGHT)
	fish_button.pressed.connect(_cast_fishing)
	var collect_button := _button(root, "AL", Vector2(-270, -160), Vector2(-205, -95))
	collect_button.set_anchors_preset(Control.PRESET_BOTTOM_RIGHT)
	collect_button.pressed.connect(_collect_fishing)
	var eat_button := _button(root, "YE", Vector2(22, -95), Vector2(92, -35))
	eat_button.set_anchors_preset(Control.PRESET_BOTTOM_LEFT)
	eat_button.pressed.connect(_eat)
	var drink_button := _button(root, "İÇ", Vector2(102, -95), Vector2(172, -35))
	drink_button.set_anchors_preset(Control.PRESET_BOTTOM_LEFT)
	drink_button.pressed.connect(_drink)
	inventory_panel = Panel.new()
	inventory_panel.position = Vector2(350, 90)
	inventory_panel.size = Vector2(580, 520)
	inventory_panel.visible = false
	root.add_child(inventory_panel)
	inventory_label = _label(inventory_panel, "", Vector2(18, 18), Vector2(550, 430), 19)
	inventory_label.autowrap_mode = TextServer.AUTOWRAP_WORD
	var craft := _button(inventory_panel, "SAL GELİŞTİR (3 ODUN + 2 HURDA)", Vector2(18, 450), Vector2(390, 500))
	craft.pressed.connect(_craft_raft)
	var close := _button(inventory_panel, "KAPAT", Vector2(410, 450), Vector2(550, 500))
	close.pressed.connect(_toggle_inventory)

func _label(parent: Control, text_value: String, pos: Vector2, size: Vector2, font_size: int) -> Label:
	var label := Label.new()
	label.text = text_value
	label.position = pos
	label.size = size
	label.add_theme_font_size_override("font_size", font_size)
	parent.add_child(label)
	return label

func _button(parent: Control, text_value: String, pos: Vector2, size: Vector2) -> Button:
	var button := Button.new()
	button.text = text_value
	button.position = pos
	button.size = size
	button.add_theme_font_size_override("font_size", 17)
	parent.add_child(button)
	return button

func _add_box(parent: Node3D, pos: Vector3, dimensions: Vector3, color: Color) -> MeshInstance3D:
	var box := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = dimensions
	box.mesh = mesh
	box.position = pos
	box.material_override = _mat(color)
	parent.add_child(box)
	return box

func _mat(color: Color) -> StandardMaterial3D:
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.roughness = 0.82
	return material

func _process(delta: float) -> void:
	intro_time += delta
	if intro_time > 7.0:
		intro_done = true
	hunger = maxf(0.0, hunger - delta * 0.035)
	thirst = maxf(0.0, thirst - delta * 0.055)
	supply_timer += delta
	if supply_timer > 7.0:
		supply_timer = 0.0
		_spawn_supply()
	fishing_timer += delta
	if fishing_active and fishing_timer > 4.0:
		fishing_active = false
		fishing_ready = true
		status_label.text = "Olta titriyor! Şimdi AL!"
	day_time = fposmod(day_time + delta / 240.0, 1.0)
	sun.rotation_degrees.x = lerpf(-15.0, -170.0, day_time)
	sun.light_energy = 0.18 + 0.82 * maxf(0.0, sin(day_time * TAU))
	ocean.position.y = -0.65 + sin(Time.get_ticks_msec() * 0.0017) * 0.12
	raft.rotation.z = sin(Time.get_ticks_msec() * 0.0012) * 0.035
	raft.rotation.x = cos(Time.get_ticks_msec() * 0.0015) * 0.025
	if inventory_panel.visible:
		_refresh_inventory()

func _physics_process(delta: float) -> void:
	if player == null:
		return
	var input_dir := move_vector
	if not OS.has_feature("mobile"):
		input_dir = Input.get_vector("ui_left", "ui_right", "ui_up", "ui_down")
	var direction := Vector3(input_dir.x, 0, input_dir.y)
	player.position += direction * delta * 3.0
	player.position.x = clampf(player.position.x, -1.7, 1.7)
	player.position.z = clampf(player.position.z, -1.0, 1.0)

func _spawn_supply() -> void:
	var supply := _add_box(self, Vector3(rng.randf_range(-5, 5), -0.25, 8), Vector3(0.5, 0.25, 0.5), Color(0.45, 0.29, 0.13))
	supply.name = "FloatingSupply"
	supply.set_meta("item", ITEMS[rng.randi_range(0, 2)])

func _add_item(item_name: String, amount: int) -> void:
	for slot in inventory:
		if slot.item == item_name:
			slot.count += amount
			return
	for slot in inventory:
		if slot.item == "":
			slot.item = item_name
			slot.count = amount
			return
	status_label.text = "Envanter dolu!"

func _remove_item(item_name: String, amount: int) -> bool:
	for slot in inventory:
		if slot.item == item_name and slot.count >= amount:
			slot.count -= amount
			if slot.count == 0:
				slot.item = ""
			return true
	return false

func _refresh_inventory() -> void:
	var lines := ["ENVANTER - 15 SLOT", ""]
	for i in SLOT_COUNT:
		var slot: Dictionary = inventory[i]
		lines.append("%02d  %s" % [i + 1, "Boş" if slot.item == "" else "%s x%d" % [slot.item, slot.count]])
	lines.append_array(["", "ÜRETİM", "Sal geliştirme: 3 Odun + 2 Hurda"])
	inventory_label.text = "\n".join(lines)

func _toggle_inventory() -> void:
	inventory_panel.visible = not inventory_panel.visible
	_refresh_inventory()

func _cast_fishing() -> void:
	if fishing_active or fishing_ready:
		status_label.text = "Önce oltadaki eşyayı al."
		return
	fishing_active = true
	fishing_timer = 0.0
	status_label.text = "Olta atıldı. Eşyanın yaklaşmasını bekle..."

func _collect_fishing() -> void:
	if fishing_ready:
		var item: String = str(ITEMS[rng.randi_range(0, 4)])
		_add_item(item, 1)
		fishing_ready = false
		status_label.text = item + " toplandı!"
	else:
		status_label.text = "Henüz hazır değil. Biraz bekle."

func _craft_raft() -> void:
	if _remove_item("Odun", 3) and _remove_item("Hurda", 2):
		_add_box(raft, Vector3(rng.randf_range(-1.2, 1.2), 0.22, rng.randf_range(-1.0, 1.0)), Vector3(0.75, 0.16, 0.3), Color(0.52, 0.32, 0.14))
		status_label.text = "Sal güçlendirildi!"
	else:
		status_label.text = "3 Odun ve 2 Hurda gerekli."

func _eat() -> void:
	if _remove_item("Yiyecek", 1):
		hunger = minf(100.0, hunger + 30.0)
		status_label.text = "Yemek yedin."
	else:
		status_label.text = "Yiyecek yok."

func _drink() -> void:
	if _remove_item("Su", 1):
		thirst = minf(100.0, thirst + 35.0)
		status_label.text = "Su içtin."
	else:
		status_label.text = "Su yok."

func _input(event: InputEvent) -> void:
	if event is InputEventScreenTouch:
		if event.pressed and event.position.x < get_viewport().size.x * 0.42 and event.position.y > get_viewport().size.y * 0.45:
			joystick_id = event.index
			joystick_origin = event.position
		elif not event.pressed and event.index == joystick_id:
			joystick_id = -1
			move_vector = Vector2.ZERO
	elif event is InputEventScreenDrag and event.index == joystick_id:
		move_vector = Vector2((event.position - joystick_origin).x, -(event.position - joystick_origin).y) / 100.0
		move_vector = move_vector.limit_length(1.0)
