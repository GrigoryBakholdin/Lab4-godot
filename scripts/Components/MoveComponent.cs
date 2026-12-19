using Godot;

// Движение по горизонтали без столкновений со стенами.
[GlobalClass]
public partial class MoveComponent : Node
{
    [Export] public float MoveSpeed { get; set; } = 1.65f;
    [Export] public float AttackDistance { get; set; } = 0.8f;
    [Export(PropertyHint.Range, "0,1,0.05")] public float SlowedSpeedMultiplier { get; set; } = 0.5f;
    private double _slowTimeRemaining;
    private CharacterBody3D _parentNode;

    public override void _Ready()
    {
        _parentNode = GetParent<CharacterBody3D>();
    }

    // Повторный удар обновляет время действия без накопления штрафа.
    public void ApplySlow(double duration)
    {
        _slowTimeRemaining = System.Math.Max(_slowTimeRemaining, duration);
    }

    public override void _PhysicsProcess(double delta)
    {
        _slowTimeRemaining = System.Math.Max(0, _slowTimeRemaining - delta);
    }

    // Возвращает true при достижении точки или дистанции атаки.
    public bool MoveToPosition(Vector3 targetPosition, double delta, float stopDistance = 0)
    {
        Vector3 position = _parentNode.GlobalPosition;
        targetPosition.Y = position.Y;
        float distance = position.DistanceTo(targetPosition);
        // Поворачиваемся к цели даже на дистанции атаки.
        if (distance > 0.001f)
            _parentNode.LookAt(targetPosition, Vector3.Up);

        float remaining = distance - stopDistance;
        if (remaining <= 0.001f)
            return true;

        float speed = _slowTimeRemaining > 0 ? MoveSpeed * SlowedSpeedMultiplier : MoveSpeed;
        float step = Mathf.Min(speed * (float)delta, remaining);
        _parentNode.GlobalPosition = position.MoveToward(targetPosition, step);
        return step >= remaining;
    }
}
