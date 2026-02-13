using System.Linq;
using UnityEngine;

namespace CatTower.Unity
{
    public sealed class TowerCatController : MonoBehaviour
    {
        [Header("Combat")]
        [SerializeField] private float range = 2.8f;
        [SerializeField] private float cooldownSeconds = 0.75f;
        [SerializeField] private int damage = 1;
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private Transform firePoint;

        private float _cooldownRemaining;
        private GameManager _gameManager;

        public void Initialize(GameManager gameManager)
        {
            _gameManager = gameManager;
        }

        private void Update()
        {
            if (_gameManager == null)
            {
                return;
            }

            _cooldownRemaining -= Time.deltaTime;
            if (_cooldownRemaining > 0f)
            {
                return;
            }

            var target = _gameManager.ActiveEnemies
                .Where(enemy => enemy != null)
                .Where(enemy => Vector3.Distance(transform.position, enemy.transform.position) <= range)
                .OrderBy(enemy => Vector3.Distance(enemy.transform.position, transform.position))
                .FirstOrDefault();

            if (target == null)
            {
                return;
            }

            _cooldownRemaining = cooldownSeconds;
            FireAt(target);
        }

        private void FireAt(EnemyCatController target)
        {
            var spawnPosition = firePoint == null ? transform.position : firePoint.position;
            var projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
            projectile.Initialize(target, damage);
        }
    }
}
