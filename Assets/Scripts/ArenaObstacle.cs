using System.Collections.Generic;
using UnityEngine;

namespace ArcaneTowers
{
    /// <summary>Перешкода в центральній зоні (руїни, барикади, розбиті машини).
    /// Наземні юніти виштовхуються з кола радіуса radius; літаючі їх ігнорують.</summary>
    public class ArenaObstacle : MonoBehaviour
    {
        public static readonly List<ArenaObstacle> All = new List<ArenaObstacle>();
        public float radius = 0.8f;

        private void OnEnable() { All.Add(this); }
        private void OnDisable() { All.Remove(this); }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
