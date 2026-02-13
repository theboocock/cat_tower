using UnityEngine;

namespace CatTower.Unity
{
    public sealed class LanePath : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Transform basePoint;

        public Transform SpawnPoint => spawnPoint;
        public Transform BasePoint => basePoint;

        public Vector3 GetDirectionToBase(Vector3 currentPosition)
        {
            var toBase = (basePoint.position - currentPosition);
            return toBase.sqrMagnitude > 0.001f ? toBase.normalized : Vector3.zero;
        }

        public bool HasReachedBase(Vector3 currentPosition, float threshold = 0.2f)
        {
            return Vector3.Distance(currentPosition, basePoint.position) <= threshold;
        }
    }
}
