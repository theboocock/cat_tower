using UnityEngine;

namespace CatTower.Unity
{
    public sealed class EnemyCatController : MonoBehaviour
    {
        [Header("Runtime")]
        [SerializeField] private float speed;
        [SerializeField] private int health;
        [SerializeField] private int reward;
        [SerializeField] private float distractionChance;
        [SerializeField] private float distractionDurationSeconds;

        private LanePath _lane;
        private GameManager _gameManager;
        private float _distractedTimeRemaining;

        public bool IsDistracted => _distractedTimeRemaining > 0f;

        public void Initialize(LanePath lane, GameManager gameManager, EnemyArchetype enemyType)
        {
            _lane = lane;
            _gameManager = gameManager;

            if (enemyType == EnemyArchetype.Ninja)
            {
                speed = 2.4f;
                health = 3;
                reward = 3;
                distractionChance = 0.08f;
                distractionDurationSeconds = 0.5f;
            }
            else
            {
                speed = 1.4f;
                health = 4;
                reward = 2;
                distractionChance = 0.18f;
                distractionDurationSeconds = 0.75f;
            }
        }

        private void Update()
        {
            if (_gameManager == null || _lane == null)
            {
                return;
            }

            if (_distractedTimeRemaining > 0f)
            {
                _distractedTimeRemaining -= Time.deltaTime;
                return;
            }

            if (Random.value < distractionChance * Time.deltaTime)
            {
                _distractedTimeRemaining = distractionDurationSeconds;
                return;
            }

            var direction = _lane.GetDirectionToBase(transform.position);
            transform.position += direction * speed * Time.deltaTime;

            if (_lane.HasReachedBase(transform.position))
            {
                _gameManager.HandleEnemyBreach(this);
            }
        }

        public void ApplyDamage(int damage)
        {
            health -= damage;
            if (health <= 0)
            {
                _gameManager.HandleEnemyDefeated(this, reward);
            }
        }
    }
}
