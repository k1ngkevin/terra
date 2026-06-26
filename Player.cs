using Godot;
using System;

public partial class Player : CharacterBody2D
{
  private const float Speed = 500f;
  private const float JumpVelocity = -400f;
  private const float Gravity = 900f;

  public override void _PhysicsProcess(double delta)
  {
    Vector2 playerVelocity = Velocity;

    float direction = Input.GetAxis("move_left", "move_right");
    playerVelocity.X = direction * Speed;

    if (!IsOnFloor())
    {
      playerVelocity.Y += Gravity * (float)delta;
    }

    if (Input.IsActionJustPressed("jump") && IsOnFloor())
    {
      playerVelocity.Y = JumpVelocity;
    }

    Velocity = playerVelocity;
		MoveAndSlide();
  }
}
