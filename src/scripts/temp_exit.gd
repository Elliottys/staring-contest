extends Node


@export var main_menu : bool;

func _input(event):
	if event.is_action_released("ui_cancel"):
		if main_menu:
			get_tree().quit()
		else:
			get_tree().change_scene_to_file("res://states/menu.tscn")
