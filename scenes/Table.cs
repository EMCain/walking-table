using System.Diagnostics;
using Godot;

public partial class Table : Area2D
{
	[Export]
	public int Speed { get; set; } = 200;
	public Vector2 ScreenSize;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ScreenSize =  GetWindow().Size;
		Debug.WriteLine($"screen size {ScreenSize}");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		var velocity = Vector2.Zero;

		if (Input.IsActionPressed("move_table_right"))
		{
			velocity.X += 1;
		}

		if (Input.IsActionPressed("move_table_left"))
		{
			velocity.X -= 1;
		}

		var animatedSprite2D = GetNode<AnimatedSprite2D>("MainTableSprite");

		if (velocity.Length() > 0)
		{
			velocity = velocity.Normalized() * Speed;
			animatedSprite2D.FlipH = velocity.X > 0;
			animatedSprite2D.Play();
		}
		else
		{
			animatedSprite2D.Stop();
		}

		Position += velocity * (float)delta;
		Position = new Vector2(
			x: Mathf.Clamp(Position.X, 0, ScreenSize.Y),
			y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
		);
	}
}
