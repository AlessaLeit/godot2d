using Godot;

public partial class Player : Area2D  
{
	[Signal]
	public delegate void HitEventHandler();
	
	[Export]
	public int Speed { get; set; } = 400;
	public Vector2 ScreenSize;
	
	public override void _Ready()
	{
		// O Main precisa continuar rodando para escutar a tecla ESC
		ProcessMode = ProcessModeEnum.Always;
		ScreenSize = GetViewportRect().Size;
	}
	
	public override void _Process(double delta)
	{
		var velocity = Vector2.Zero;
		if (Input.IsActionPressed("move_right")) velocity.X += 1;
		if (Input.IsActionPressed("move_left")) velocity.X -= 1;
		if (Input.IsActionPressed("move_down")) velocity.Y += 1;
		if (Input.IsActionPressed("move_up")) velocity.Y -= 1;

		var animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		if (velocity.Length() > 0)
		{
			velocity = velocity.Normalized() * Speed;
			animatedSprite2D.Play();
		}
		else
		{
			animatedSprite2D.Stop();
		}
		
		Position += velocity * (float)delta;
		Position = new Vector2(
			x: Mathf.Clamp(Position.X, 0, ScreenSize.X),
			y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
		);
		
		if (velocity.X != 0)
		{
			animatedSprite2D.Animation = "walk";
			animatedSprite2D.FlipV = false;
			animatedSprite2D.FlipH = velocity.X < 0;
		}
		else if (velocity.Y != 0)
		{
			animatedSprite2D.Animation = "up";
			animatedSprite2D.FlipV = velocity.Y > 0;
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		Hide(); 

		// 1. PRIMEIRO colocamos na fila: "Desative a colisão"
		GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
		
		// 2. SÓ DEPOIS emitimos o sinal (que vai reativar a colisão logo em seguida)
		EmitSignal(SignalName.Hit);
	}

	public void Start(Vector2 position)
	{
		Position = position;
		Show();
		// Reativa a colisão usando o nome da propriedade para evitar erros
		GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred("disabled", false);
	}
}
