using Godot;
using System;
using System.Threading.Tasks;


public partial class Player : CharacterBody2D
{
	[Export] AnimatedSprite2D _AnimatedSprite2D;
	AnimationPlayer _AnimationPlayer;
	[Export]public float Speed = 300.0f;
	[Export]String[] _Array_Skill = [];
	[Export] public float[] _Array_Cooldown_Skill = {};
	private ulong[] _NextUseSkill = new ulong[10];
	[Export]String[] _Array_Skill_Res = [];
	[Export]int[] _Array_Damage_Skill = [];
	Node2D _Luva1; Node2D _Luva2;
	[Export] Node2D Luvas;
	AnimatedSprite2D _spriteLuva1;
	AnimatedSprite2D _spriteLuva2;
	bool CanMove = true;
	bool Death=false;
	[Export]public float JumpVelocity = -400.0f;
    public override void _Ready()
    {
		_Luva1 = Luvas.GetNode<Node2D>("Luva1");
		_Luva2 = Luvas.GetNode<Node2D>("Luva2");
		_spriteLuva1 = GetNodeOrNull<AnimatedSprite2D>("Luva1/AnimatedSprite2D");
	_spriteLuva2 = GetNodeOrNull<AnimatedSprite2D>("Luva2/AnimatedSprite2D");
		_AnimationPlayer = Luvas.GetNode<AnimationPlayer>("AnimationPlayer");
	
    }

	public override void _PhysicsProcess(double delta)
	{
		Vector2 vel = Velocity;

		// Add the gravity.
		if (!IsOnFloor() && CanMove && !Death)
		{
			vel += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			vel.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		float direction = (Input.IsKeyPressed(Key.D) ? 1.0f :0.0f) - (Input.IsKeyPressed(Key.A) ? 1.0f : 0.0f);
		if (CanMove && !Death){
			if (Mathf.Abs(direction)>0){
			_AnimatedSprite2D.Play("Walking");
			}
			else
			{
			if (_AnimatedSprite2D.Animation=="Walking") _AnimatedSprite2D.Play("default");
			}
		if (direction == 1)
			{
			
			}
		else if (direction == -1)
			{
				
				
			}
		vel.X = direction*Speed;
		Velocity = vel;
		}
		else
		{
			if (_AnimatedSprite2D.Animation=="Walking") _AnimatedSprite2D.Play("Default");
			Velocity=new Vector2(0,0);
		}
		MoveAndSlide();
	}
    public override void _Process(double delta)
    {
		if (Input.IsActionJustPressed("Ataque1"))
		{
			GD.Print("Pressed 'e'");
			_Execuar_Skil(0);
		}
		;
    }


	private async Task _Execuar_Skil(int Skill_Number)
	{
	try{	
	ulong now = Time.GetTicksMsec();
		if (now<_NextUseSkill[Skill_Number]) {return;}
		float cdSeg = Skill_Number<_Array_Cooldown_Skill.Length?_Array_Cooldown_Skill[Skill_Number] : 0.5f;
		_NextUseSkill[Skill_Number] = now + (ulong)(cdSeg * 1000.0f);
		var Ataque = _Array_Skill[Skill_Number];
		var AtaqueRes = _Array_Skill_Res[Skill_Number];
		var Damage = _Array_Damage_Skill[Skill_Number];
		if (Ataque != null)
		{
			CanMove = false;
			Luva.IsAttaking=true;
			_Luva1.SetMeta("CanDamage",true);
			_Luva2.SetMeta("CanDamage",true);
			_Luva1.SetMeta("Damage", Damage);
			_Luva2.SetMeta("Damage", Damage);
			_AnimatedSprite2D.Play(Ataque);
			_AnimationPlayer.Play(Ataque);
			await ToSignal(_AnimationPlayer,AnimationPlayer.SignalName.AnimationFinished);
			_AnimatedSprite2D.Play(AtaqueRes);
			_AnimationPlayer.Play(AtaqueRes);
			await ToSignal(_AnimationPlayer,AnimationPlayer.SignalName.AnimationFinished);
			Luva.IsAttaking=false;
			_Luva1.SetMeta("CanDamage",false);
			_Luva2.SetMeta("CanDamage",false);
			CanMove=true;
		}
	}catch(System.Exception ex)
		{
			GD.PrintErr("Erro ", ex);
		}
	}
	
private void flip(int flip)
	{
		
	}
}
