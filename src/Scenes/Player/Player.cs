using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public const float Speed = 500.0f;
	public const float Deceleration = 1500.0f;
	public const float Acceleration = 700.0f;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		Vector2 direction = Input.GetVector("LEFT", "RIGHT", "UP", "DOWN");

		if (direction != Vector2.Zero) {
			// velocity = direction * Speed;
			velocity.X = Mathf.MoveToward(velocity.X, direction.X * Speed, Acceleration * (float)delta);
			velocity.Y = Mathf.MoveToward(velocity.Y, direction.Y * Speed, Acceleration * (float)delta);
		}
		else {
			velocity.X = Mathf.MoveToward(velocity.X, direction.X * Speed, Deceleration * (float)delta);
			velocity.Y = Mathf.MoveToward(velocity.Y, direction.Y * Speed, Deceleration * (float)delta);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
