using Godot;
using System;

public partial class Main : Node
{
	[Export]
	public PackedScene MobScene { get; set; }

	private int _score;
	private int _lives;
	private float _speedMultiplier = 1.0f;

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		// Forçamos os nós vitais do jogo a PAUSAR quando o GetTree().Paused for true
		GetNode<Player>("Player").ProcessMode = ProcessModeEnum.Pausable;
		GetNode<Timer>("MobTimer").ProcessMode = ProcessModeEnum.Pausable;
		GetNode<Timer>("ScoreTimer").ProcessMode = ProcessModeEnum.Pausable;
		GetNode<Timer>("StartTimer").ProcessMode = ProcessModeEnum.Pausable;
		GetNode<Path2D>("MobPath").ProcessMode = ProcessModeEnum.Pausable;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("ui_cancel"))
		{
			GetTree().Paused = !GetTree().Paused;
			var hud = GetNode<Hud>("HUD");
			if (GetTree().Paused) hud.ShowMessage("Pausado");
			else hud.ShowMessage(""); 
		}
	}

	public void NewGame()
	{
		_score = 0;
		_lives = 3; 
		_speedMultiplier = 1.0f;

		var hud = GetNode<Hud>("HUD");
		hud.UpdateScore(_score);
		hud.UpdateLives(_lives);
		hud.ShowMessage("Get Ready!");
		GetNode<AudioStreamPlayer>("GameStart").Play(); 

		Clearmobs(); // Limpa mobs antes de começar

		var player = GetNode<Player>("Player");
		var startPosition = GetNode<Marker2D>("StartPosition");
		player.Start(startPosition.Position);

		GetNode<Timer>("StartTimer").Start();
		GetNode<AudioStreamPlayer>("Music").Play();
	}

	public void OnPlayerHit()
	{
		_lives -= 1;
		GetNode<Hud>("HUD").UpdateLives(_lives);
		GetNode<AudioStreamPlayer>("Collision").Play(); 


		if (_lives <= 0)
		{
			GetNode<AudioStreamPlayer>("DeathSound").Play(); 
			GameOver();
		}
		else
		{
			// CRÍTICO: Limpar os mobs IMEDIATAMENTE antes de resetar o player
			Clearmobs();
			
			var player = GetNode<Player>("Player");
			var startPosition = GetNode<Marker2D>("StartPosition");
			GetNode<AudioStreamPlayer>("GameStart").Play(); 
			player.Start(startPosition.Position);
		}
	}

	// Função auxiliar para garantir que os mobs sumam
	private void Clearmobs()
	{
		// Tenta pelo grupo
		GetTree().CallGroup("mobs", Node.MethodName.QueueFree);
		
		// Backup: Tenta achar qualquer nó Mob se o grupo falhar
		foreach (Node node in GetTree().GetNodesInGroup("mobs"))
		{
			node.QueueFree();
		}
	}

	public void GameOver()
	{
		GetNode<Timer>("MobTimer").Stop();
		GetNode<Timer>("ScoreTimer").Stop();
		GetNode<Hud>("HUD").ShowGameOver();
		GetNode<AudioStreamPlayer>("Music").Stop();
	}

	private void OnScoreTimerTimeout()
	{
		_score++;
		GetNode<Hud>("HUD").UpdateScore(_score);
		_speedMultiplier += 0.05f;
	}

	private void OnStartTimerTimeout()
	{
		GetNode<Timer>("MobTimer").Start();
		GetNode<Timer>("ScoreTimer").Start();
	}
	
	private void OnMobTimerTimeout()
	{
		Mob mob = MobScene.Instantiate<Mob>();
		
		// MUITO IMPORTANTE: Adiciona o mob ao grupo via código para não ter erro no Editor!
		mob.AddToGroup("mobs");

		var mobSpawnLocation = GetNode<PathFollow2D>("MobPath/MobSpawnLocation");
		mobSpawnLocation.ProgressRatio = GD.Randf();
		float direction = mobSpawnLocation.Rotation + Mathf.Pi / 2;
		mob.Position = mobSpawnLocation.Position;
		direction += (float)GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);
		mob.Rotation = direction;
		var velocity = new Vector2((float)GD.RandRange(150.0, 250.0) * _speedMultiplier, 0);
		mob.LinearVelocity = velocity.Rotated(direction);

		AddChild(mob);
	}
}
