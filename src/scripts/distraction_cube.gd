extends CSGBox3D

var seconds_to_visible : float
var visible_time : float


# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	seconds_to_visible = 5.0


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	visible_time -= delta
	seconds_to_visible -= delta
	
	if visible_time > 0:
		visible = true;
		position = Vector3(randf() * 1.5, randf() * 0.5, randf() * 0.8)
	else:
		visible = false
	
	if seconds_to_visible <= 0:
		visible_time = randf_range(2.0, 8.0)
		seconds_to_visible = randf_range(8.0, 16.0)
	
	
