using System.Collections.Generic;
using UnityEngine;

namespace ArcaneTowers
{
    public class ArenaLayout : MonoBehaviour
    {
        public static ArenaLayout Instance { get; private set; }

        [SerializeField] private Transform[] leftRoad;
        [SerializeField] private Transform[] rightRoad;

        [SerializeField] private Tower playerFortress;
        [SerializeField] private Tower playerLeftTower;
        [SerializeField] private Tower playerRightTower;

        [SerializeField] private Tower aiFortress;
        [SerializeField] private Tower aiLeftTower;
        [SerializeField] private Tower aiRightTower;

        [SerializeField] private float roadX = 3f;
        [SerializeField] private float spawnYMin = 2.5f;
        [SerializeField] private float spawnYMax = 7.5f;
        [SerializeField] private float spawnHalfWidth = 1.2f;

        [SerializeField]
        private Vector2 arenaHalfSize = new Vector2(6f, 10f);

        private void Awake()
        {
            Instance = this;
        }

        public List<Vector2> GetRoute(Team team, Lane lane)
        {
            var road = lane == Lane.Left
                ? leftRoad
                : rightRoad;

            var route = new List<Vector2>();

            foreach (var t in road)
            {
                if (t != null)
                    route.Add(t.position);
            }

            if (team == Team.AI)
                route.Reverse();

            return route;
        }

        public Tower GetTower(Team team, Lane lane)
        {
            return team == Team.Player
                ? (lane == Lane.Left
                    ? playerLeftTower
                    : playerRightTower)
                : (lane == Lane.Left
                    ? aiLeftTower
                    : aiRightTower);
        }

        public Tower GetFortress(Team team)
        {
            return team == Team.Player
                ? playerFortress
                : aiFortress;
        }

        public Damageable GetObjective(
            Team attacker, Lane lane)
        {
            var tower = GetTower(
                attacker.Opposite(), lane);

            if (tower != null && !tower.Health.IsDead)
                return tower.Health;

            var fortress = GetFortress(
                attacker.Opposite());

            return fortress != null &&
                   !fortress.Health.IsDead
                ? fortress.Health
                : null;
        }

        public float TotalStructureHP(Team team)
        {
            float sum = 0f;

            foreach (var tower in new[]
            {
                GetFortress(team),
                GetTower(team, Lane.Left),
                GetTower(team, Lane.Right)
            })
            {
                if (tower != null && !tower.Health.IsDead)
                    sum += tower.Health.CurrentHP;
            }

            return sum;
        }

        public bool IsInsideArena(Vector2 p)
        {
            return Mathf.Abs(p.x) <= arenaHalfSize.x &&
                   Mathf.Abs(p.y) <= arenaHalfSize.y;
        }

        public bool IsOwnHalf(Team team, Vector2 p)
        {
            return IsInsideArena(p) &&
                   p.y * -team.Forward() > 0f;
        }

        public float GetSpawnFootprint(UnitData unit)
        {
            return unit.bodyRadius +
                   (unit.spawnCount > 1
                       ? unit.spawnSpread
                       : 0.1f);
        }

        public bool CanSpawnAt(
            Team team,
            Vector2 p,
            float radius,
            UnitLayer layer)
        {
            if (!IsOwnHalf(team, p))
                return false;

            if (Mathf.Abs(p.x) + radius >
                arenaHalfSize.x)
                return false;

            if (Mathf.Abs(p.y) + radius >
                arenaHalfSize.y)
                return false;

            if (Mathf.Abs(p.y) < radius)
                return false;

            foreach (var d in Damageable.All)
            {
                if (d == null ||
                    d.IsDead ||
                    d.Layer != UnitLayer.Building)
                    continue;

                if (Vector2.Distance(p, d.Position) <
                    radius + d.BodyRadius)
                    return false;
            }

            if (layer != UnitLayer.Air)
            {
                foreach (var obstacle in ArenaObstacle.All)
                {
                    if (obstacle == null)
                        continue;

                    if (Vector2.Distance(
                        p, obstacle.transform.position)
                        < radius + obstacle.radius)
                        return false;
                }
            }

            return true;
        }

        public bool TryFindSpawnPosition(
            Team team,
            Vector2 requested,
            UnitData unit,
            out Vector2 pos,
            out Lane lane)
        {
            pos = requested;

            lane = requested.x < 0f
                ? Lane.Left
                : Lane.Right;

            if (unit == null || !IsOwnHalf(team, requested))
                return false;

            float radius = GetSpawnFootprint(unit);

            if (radius >= arenaHalfSize.x ||
                radius * 2f >= arenaHalfSize.y)
                return false;

            if (CanSpawnAt(team, requested, radius, unit.layer))
                return true;

            float side = -team.Forward();

            Vector2 center = new Vector2(
                Mathf.Clamp(
                    requested.x,
                    -arenaHalfSize.x + radius,
                    arenaHalfSize.x - radius),

                side * Mathf.Clamp(
                    requested.y * side,
                    radius,
                    arenaHalfSize.y - radius));

            float maxDistance = 1.5f;

            float bestDistance = float.MaxValue;

            bool found = false;

            for (int ring = 0; ring <= 15; ring++)
            {
                float distance = ring * 0.1f;

                int samples = ring == 0 ? 1 : 32;

                for (int i = 0; i < samples; i++)
                {
                    float angle =
                        i * Mathf.PI * 2f / samples;

                    Vector2 candidate = center + new Vector2(
                        Mathf.Cos(angle),
                        Mathf.Sin(angle)) * distance;

                    float offset =
                        Vector2.Distance(requested, candidate);

                    if (offset > maxDistance ||
                        offset >= bestDistance)
                        continue;

                    if (!CanSpawnAt(
                        team, candidate, radius, unit.layer))
                        continue;

                    bestDistance = offset;

                    pos = candidate;

                    found = true;
                }
            }

            if (found)
            {
                lane = pos.x < 0f
                    ? Lane.Left
                    : Lane.Right;
            }

            return found;
        }
        public Vector2 ClampToSpawnZone(
            Team team,
            Vector2 world,
            out Lane lane)
        {
            lane = world.x < 0f
                ? Lane.Left
                : Lane.Right;

            return ClampToArena(world);
        }

        public bool TryGetRandomSpawnPoint(
            Team team,
            Lane lane,
            UnitData unit,
            out Vector2 pos)
        {
            float side = -team.Forward();
            float radius = GetSpawnFootprint(unit);

            for (int i = 0; i < 40; i++)
            {
                float x = Random.Range(
                    0.2f,
                    arenaHalfSize.x - radius);

                if (lane == Lane.Left)
                    x = -x;

                float y = side * Random.Range(
                    radius + 0.1f,
                    arenaHalfSize.y - radius);

                Vector2 candidate = new Vector2(x, y);

                if (CanSpawnAt(
                    team, candidate, radius, unit.layer))
                {
                    pos = candidate;
                    return true;
                }
            }

            pos = Vector2.zero;
            return false;
        }

        public Vector2 GetRandomSpawnPoint(
            Team team, Lane lane)
        {
            float x = lane == Lane.Left
                ? -roadX
                : roadX;

            float side = -team.Forward();

            return new Vector2(
                x + Random.Range(
                    -spawnHalfWidth, spawnHalfWidth),
                side * Random.Range(spawnYMin, spawnYMax));
        }

        public Vector2 ClampToArena(Vector2 p)
        {
            return new Vector2(
                Mathf.Clamp(
                    p.x, -arenaHalfSize.x, arenaHalfSize.x),
                Mathf.Clamp(
                    p.y, -arenaHalfSize.y, arenaHalfSize.y));
        }

        [ContextMenu("Створити дефолтні waypoints")]
        private void BuildDefaultWaypoints()
        {
            leftRoad = CreateRoad("LeftRoad", -roadX);
            rightRoad = CreateRoad("RightRoad", roadX);
        }

        private Transform[] CreateRoad(
            string roadName, float x)
        {
            var parent = new GameObject(roadName).transform;

            parent.SetParent(transform, false);

            float[] ys = { -4.5f, -1.5f, 1.5f, 4.5f };

            var points = new Transform[ys.Length];

            for (int i = 0; i < ys.Length; i++)
            {
                var p =
                    new GameObject("WP_" + i).transform;

                p.SetParent(parent, false);

                p.localPosition =
                    new Vector3(x, ys[i], 0f);

                points[i] = p;
            }

            return points;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;

            DrawRoad(leftRoad);
            DrawRoad(rightRoad);

            Gizmos.color = Color.cyan;

            Gizmos.DrawWireCube(
                Vector3.zero,
                (Vector3)(arenaHalfSize * 2f));

            Gizmos.DrawWireCube(
                new Vector3(0f, -arenaHalfSize.y / 2f, 0f),
                new Vector3(
                    arenaHalfSize.x * 2f,
                    arenaHalfSize.y,
                    0f));

            Gizmos.color = Color.red;

            Gizmos.DrawWireCube(
                new Vector3(0f, arenaHalfSize.y / 2f, 0f),
                new Vector3(
                    arenaHalfSize.x * 2f,
                    arenaHalfSize.y,
                    0f));
        }

        private void DrawRoad(Transform[] road)
        {
            if (road == null)
                return;

            for (int i = 0; i < road.Length; i++)
            {
                if (road[i] == null)
                    continue;

                Gizmos.DrawSphere(
                    road[i].position, 0.12f);

                if (i > 0 && road[i - 1] != null)
                {
                    Gizmos.DrawLine(
                        road[i - 1].position,
                        road[i].position);
                }
            }
        }
    }
}