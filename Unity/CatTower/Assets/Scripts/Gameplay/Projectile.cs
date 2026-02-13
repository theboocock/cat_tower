using UnityEngine;

namespace CatTower.Unity
{
    public sealed class Projectile : MonoBehaviour
    {
        [SerializeField] private float travelSpeed = 8f;

        private EnemyCatController _target;
        private int _damage;

        public void Initialize(EnemyCatController target, int damage)
        {
            _target = target;
            _damage = damage;
        }

        private void Update()
        {
            if (_target == null)
            {
                Destroy(gameObject);
                return;
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                _target.transform.position,
                travelSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, _target.transform.position) <= 0.05f)
            {
                _target.ApplyDamage(_damage);
                Destroy(gameObject);
            }
        }
    }
}
