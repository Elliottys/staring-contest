extends Sprite3D

var location = Vector3.ZERO
var lifetime = 0.0

func _ready() -> void:
	location = position


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	lifetime += delta
	position = location + Vector3.UP * (sin(lifetime) / 100)
