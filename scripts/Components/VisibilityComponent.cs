using Godot;

// Область ограничивает дальность поиска, луч проверяет препятствия.
[GlobalClass]
public partial class VisibilityComponent : Area3D
{
    private CharacterBody3D _parentNode;

    public override void _Ready()
    {
        _parentNode = GetParent<CharacterBody3D>();
    }

    // У мебели центр модели смещён относительно начала координат узла.
    public static Vector3 TargetPoint(Node3D body)
    {
        return body.GetNodeOrNull<CollisionShape3D>("CollisionShape3D")?.GlobalPosition
            ?? body.GlobalPosition;
    }

    public Node3D GetTarget()
    {
        Node3D nearest = null;
        float bestDistance = float.PositiveInfinity;
        foreach (Node3D body in GetOverlappingBodies())
        {
            if (body == _parentNode || body.IsQueuedForDeletion() ||
                body is ILockable { IsLocked: true } ||
                (body is not Player && body is not IDamageable))
                continue;

            Vector3 point = TargetPoint(body);
            float distance = GlobalPosition.DistanceSquaredTo(point);
            if (body is not Player && distance >= bestDistance)
                continue;

            var query = PhysicsRayQueryParameters3D.Create(GlobalPosition, point, CollisionMask);
            query.HitFromInside = true;
            var hit = GetWorld3D().DirectSpaceState.IntersectRay(query);
            if (hit.Count == 0 || hit["collider"].AsGodotObject() != body)
                continue;

            if (body is Player)
                return body;

            nearest = body;
            bestDistance = distance;
        }
        return nearest;
    }
}
