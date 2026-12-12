using Godot;
using System;
using System.Numerics;

public partial class Luva : Node2D
{

	[Export] CharacterBody2D Player;
	[Export] Godot.Vector2 offeset_base = new(0,0);
	[Export] float Suavedade = 12.0f;
	[Export] Node2D Dad;
	public static bool IsAttaking=false;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (Player==null) Player = GetTree().CurrentScene.GetNode<CharacterBody2D>("CharacterBody2D");
		GlobalPosition = Player.GlobalPosition+offeset_base;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Player == null)
		{
			return;
		}
		var Direction=Player.GlobalPosition + offeset_base;
		if (!IsAttaking)
		{
			var peso = 1.0f -Mathf.Exp(-Suavedade * (float)delta);
			GlobalPosition = GlobalPosition.Lerp(Direction, peso);
		}
		else
		{
		

			GlobalPosition = Direction;
			Dad.GlobalPosition = GlobalPosition;
		}
	}
}
