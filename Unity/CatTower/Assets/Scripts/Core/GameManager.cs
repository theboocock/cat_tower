using System.Collections.Generic;
using UnityEngine;

namespace CatTower.Unity
{
    public sealed class GameManager : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private List<LanePath> lanes = new();
        [SerializeField] private List<TowerCatController> towers = new();
        [SerializeField] private EnemyCatController strayPrefab;
        [SerializeField] private EnemyCatController ninjaPrefab;

        [Header("Game State")]
        [SerializeField] private int lives = 12;
        [SerializeField] private int fishTreats;

        [Header("Wave Tuning")]
        [SerializeField] private float spawnIntervalSeconds = 1.2f;
        [SerializeField] private int waveCount = 6;

        private readonly List<EnemyCatController> _activeEnemies = new();
        private readonly Queue<SpawnOrder> _pendingSpawns = new();
        private float _spawnTimer;

        public IReadOnlyList<EnemyCatController> ActiveEnemies => _activeEnemies;

        private void Start()
        {
            BuildDefaultSpawnQueue();
            foreach (var tower in towers)
            {
                tower.Initialize(this);
            }
        }

        private void Update()
        {
            _spawnTimer += Time.deltaTime;
            if (_pendingSpawns.Count > 0 && _spawnTimer >= spawnIntervalSeconds)
            {
                _spawnTimer = 0f;
                SpawnNext();
            }
        }

        private void BuildDefaultSpawnQueue()
        {
            for (var i = 0; i < waveCount; i++)
            {
                _pendingSpawns.Enqueue(new SpawnOrder(i % lanes.Count, EnemyArchetype.Stray));
                _pendingSpawns.Enqueue(new SpawnOrder((i + 1) % lanes.Count, EnemyArchetype.Ninja));
            }
        }

        private void SpawnNext()
        {
            var spawn = _pendingSpawns.Dequeue();
            var lane = lanes[spawn.LaneIndex];
            var prefab = spawn.Type == EnemyArchetype.Stray ? strayPrefab : ninjaPrefab;

            var enemy = Instantiate(prefab, lane.SpawnPoint.position, Quaternion.identity);
            enemy.Initialize(lane, this, spawn.Type);
            _activeEnemies.Add(enemy);
        }

        public void HandleEnemyDefeated(EnemyCatController enemy, int reward)
        {
            if (_activeEnemies.Contains(enemy))
            {
                _activeEnemies.Remove(enemy);
            }

            fishTreats += reward;
            Destroy(enemy.gameObject);
        }

        public void HandleEnemyBreach(EnemyCatController enemy)
        {
            if (_activeEnemies.Contains(enemy))
            {
                _activeEnemies.Remove(enemy);
            }

            lives = Mathf.Max(0, lives - 1);
            Destroy(enemy.gameObject);
        }

        private readonly struct SpawnOrder
        {
            public readonly int LaneIndex;
            public readonly EnemyArchetype Type;

            public SpawnOrder(int laneIndex, EnemyArchetype type)
            {
                LaneIndex = laneIndex;
                Type = type;
            }
        }
    }
}
