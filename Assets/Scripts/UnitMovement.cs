using System.Collections.Generic;
using UnityEngine;

namespace ArcaneTowers
{
    public class UnitMovement : MonoBehaviour
    {
        private Unit unit;
        private List<Vector2> route;
        private int index;

        private Damageable avoidedBuilding;
        private float avoidanceSide;

        public void Init(Unit owner, List<Vector2> routePoints)
        {
            unit = owner;
            route = routePoints;

            index = route.Count;

            Vector2 pos = transform.position;
            float fwd = unit.Team.Forward();

            for (int i = 0; i < route.Count; i++)
            {
                if ((route[i].y - pos.y) * fwd > 0.2f)
                {
                    index = i;
                    break;
                }
            }

            if (unit.Data.layer == UnitLayer.Air)
                index = route.Count;
        }

        public void FollowRoute()
        {
            Vector2 pos = transform.position;
            float fwd = unit.Team.Forward();

            while (index < route.Count &&
                   ((route[index].y - pos.y) * fwd <= 0.15f ||
                    IsInsideFriendlyBuilding(route[index])))
            {
                index++;
            }

            Vector2 goal;

            if (index < route.Count)
            {
                goal = route[index];
            }
            else
            {
                Damageable objective = ArenaLayout.Instance
                    .GetObjective(unit.Team, unit.Lane);

                if (objective == null)
                    return;

                goal = objective.Position;
            }

            Step(goal);
        }

        public void MoveTowards(
            Vector2 target,
            float stopDistance)
        {
            if (Vector2.Distance(transform.position, target)
                > stopDistance)
            {
                Step(target);
            }
        }

        private void Step(Vector2 target)
        {
            Vector2 pos = transform.position;

            float step =
                unit.Data.moveSpeed * Time.deltaTime;

            Vector2 next;

            if (unit.Data.layer == UnitLayer.Air)
            {
                next = Vector2.MoveTowards(
                    pos, target, step);
            }
            else
            {
                Vector2 direction =
                    GetMovementDirection(pos, target);

                next = pos + direction *
                    Mathf.Min(step, Vector2.Distance(pos, target));

                next = ResolveObstacles(next);
                next = ResolveFriendlyBuildings(next);
            }

            unit.Face(next - pos);

            transform.position = next;
        }

        private bool IsFriendlyBuilding(Damageable d)
        {
            return d != null &&
                   !d.IsDead &&
                   d.Team == unit.Team &&
                   d.Layer == UnitLayer.Building;
        }

        private float GetAvoidanceRadius(Damageable building)
        {
            return Mathf.Max(0.7f, building.BodyRadius)
                   + unit.Data.bodyRadius
                   + 0.12f;
        }

        private bool IsInsideFriendlyBuilding(Vector2 point)
        {
            if (unit.Data.layer == UnitLayer.Air)
                return false;

            foreach (var building in Damageable.All)
            {
                if (!IsFriendlyBuilding(building))
                    continue;

                if (Vector2.Distance(
                    point, building.Position)
                    < GetAvoidanceRadius(building))
                {
                    return true;
                }
            }

            return false;
        }

        private Vector2 GetMovementDirection(
            Vector2 pos,
            Vector2 target)
        {
            Vector2 delta = target - pos;

            if (delta.sqrMagnitude < 0.0001f)
                return Vector2.zero;

            Vector2 direct = delta.normalized;

            Damageable blocker =
                FindBlockingBuilding(pos, target);

            if (blocker == null)
            {
                avoidedBuilding = null;
                return direct;
            }

            Vector2 radial = pos - blocker.Position;

            float distance = radial.magnitude;

            Vector2 normal = distance > 0.001f
                ? radial / distance
                : Vector2.right;

            Vector2 tangent =
                new Vector2(-normal.y, normal.x);

            if (avoidedBuilding != blocker)
            {
                avoidedBuilding = blocker;

                float score = Vector2.Dot(
                    tangent,
                    target - blocker.Position);

                if (Mathf.Abs(score) < 0.001f)
                {
                    float preferredX =
                        unit.Lane == Lane.Left ? -1f : 1f;

                    avoidanceSide =
                        tangent.x * preferredX >= 0f
                            ? 1f
                            : -1f;
                }
                else
                {
                    avoidanceSide =
                        score >= 0f ? 1f : -1f;
                }
            }

            float radius = GetAvoidanceRadius(blocker);

            if (distance <= radius + 0.03f)
            {
                return (
                    tangent * avoidanceSide +
                    normal * 0.15f
                ).normalized;
            }

            float ratio = Mathf.Clamp01(
                radius / distance);

            float inward = Mathf.Sqrt(
                Mathf.Max(0f, 1f - ratio * ratio));

            return (
                tangent * avoidanceSide * ratio -
                normal * inward
            ).normalized;
        }

        private Damageable FindBlockingBuilding(
            Vector2 from,
            Vector2 to)
        {
            Damageable nearest = null;

            float bestDistance = float.MaxValue;

            Vector2 segment = to - from;
            float lengthSquared = segment.sqrMagnitude;

            if (lengthSquared < 0.0001f)
                return null;

            foreach (var building in Damageable.All)
            {
                if (!IsFriendlyBuilding(building))
                    continue;

                float t = Mathf.Clamp01(
                    Vector2.Dot(
                        building.Position - from,
                        segment)
                    / lengthSquared);

                Vector2 closest = from + segment * t;

                float radius = GetAvoidanceRadius(building);

                if (Vector2.Distance(
                    closest, building.Position)
                    >= radius)
                    continue;

                float distance = Vector2.Distance(
                    from, building.Position);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = building;
                }
            }

            return nearest;
        }

        private Vector2 ResolveFriendlyBuildings(Vector2 p)
        {
            foreach (var building in Damageable.All)
            {
                if (!IsFriendlyBuilding(building))
                    continue;

                Vector2 delta = p - building.Position;

                float min = GetAvoidanceRadius(building);
                float dist = delta.magnitude;

                if (dist < min)
                {
                    Vector2 direction = dist > 0.001f
                        ? delta / dist
                        : Vector2.right;

                    p = building.Position + direction * min;
                }
            }

            return p;
        }

        private Vector2 ResolveObstacles(Vector2 p)
        {
            foreach (var o in ArenaObstacle.All)
            {
                Vector2 delta =
                    p - (Vector2)o.transform.position;

                float min =
                    o.radius + unit.Data.bodyRadius;

                float dist = delta.magnitude;

                if (dist < min)
                {
                    Vector2 direction = dist > 0.001f
                        ? delta / dist
                        : Vector2.right;

                    p += direction * (min - dist);
                }
            }

            return p;
        }
    }
}