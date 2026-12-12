extends Camera2D
@export var Player:CharacterBody2D
@export var smooth_speed:=10.0
@export var  suavidade:float=10.2
@export var deathzone:=Vector2(128,128)

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	if Player==null:
		Player = get_tree().get_first_node_in_group("Player")
		if not Player:
			print("Erro encontrar o player verifique")
		global_position=Player.global_position
	pass # Replace with function body.


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	if Player:
		var diferenca := Player.global_position - global_position
		var alvo := global_position
		if abs(diferenca.y)>deathzone.y:
			alvo.y=Player.global_position.y - sign(diferenca.y)*deathzone.y
		if abs(diferenca.x)>deathzone.x:
			alvo.x=Player.global_position.x - sign(diferenca.x)*deathzone.x
		var peso := 1.0-exp(-suavidade*delta)
		global_position=global_position.lerp(alvo,peso)
	pass
