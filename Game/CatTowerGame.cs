namespace CatTower;

public sealed class CatTowerGame
{
    private readonly Random _random;
    private readonly List<EnemyCat> _enemies = [];
    private readonly List<TowerCat> _towers = [];
    private int _lives = 12;
    private int _fishTreats = 0;

    public CatTowerGame(int seed)
    {
        _random = new Random(seed);
    }

    public void SetupDefaultScenario()
    {
        _towers.Add(new TowerCat(name: "Sniper Siamese", lane: 0, range: 3, damage: 2, cooldownTicks: 2));
        _towers.Add(new TowerCat(name: "Tabby Thrower", lane: 1, range: 2, damage: 1, cooldownTicks: 1));
        _towers.Add(new TowerCat(name: "Maine Coon Mortar", lane: 2, range: 4, damage: 3, cooldownTicks: 3));

        for (var i = 0; i < 5; i++)
        {
            _enemies.Add(EnemyCat.CreateStray(i % 3, spawnTick: i * 4));
            _enemies.Add(EnemyCat.CreateNinja(i % 3, spawnTick: i * 6 + 2));
        }
    }

    public void Run(int maxTicks)
    {
        Console.WriteLine("=== Cat Tower: Text Prototype ===");

        for (var tick = 0; tick <= maxTicks && _lives > 0; tick++)
        {
            SpawnEnemies(tick);
            UpdateEnemies(tick);
            FireTowers(tick);
            CleanupDefeated();

            if (tick % 5 == 0)
            {
                Console.WriteLine($"Tick {tick,3}: lives={_lives}, fishTreats={_fishTreats}, activeEnemies={_enemies.Count(e => e.IsActive)}");
            }

            if (_enemies.All(e => !e.IsActive && e.SpawnTick <= tick))
            {
                Console.WriteLine("All cat waves cleared! The tower stands.");
                break;
            }
        }

        Console.WriteLine(_lives > 0
            ? $"Victory! Remaining lives: {_lives}. Fish treats earned: {_fishTreats}."
            : "Defeat. The cat swarm reached the yarn vault.");
    }

    private void SpawnEnemies(int tick)
    {
        foreach (var enemy in _enemies.Where(e => e.SpawnTick == tick))
        {
            enemy.IsActive = true;
            Console.WriteLine($"[Spawn] {enemy.Name} enters lane {enemy.Lane} with {enemy.Health} HP.");
        }
    }

    private void UpdateEnemies(int tick)
    {
        foreach (var enemy in _enemies.Where(e => e.IsActive))
        {
            enemy.TickBehavior(_random);

            if (enemy.IsDistracted)
            {
                Console.WriteLine($"[Distracted] {enemy.Name} got distracted by a laser dot in lane {enemy.Lane}.");
                continue;
            }

            enemy.Position += enemy.Speed;
            if (enemy.Position >= EnemyCat.BasePosition)
            {
                enemy.IsActive = false;
                _lives--;
                Console.WriteLine($"[Breach] {enemy.Name} slipped past defenses. Lives now {_lives}.");
            }
        }
    }

    private void FireTowers(int tick)
    {
        foreach (var tower in _towers)
        {
            if (!tower.ReadyToFire(tick))
            {
                continue;
            }

            var target = _enemies
                .Where(e => e.IsActive && e.Lane == tower.Lane && EnemyCat.BasePosition - e.Position <= tower.Range)
                .OrderByDescending(e => e.Position)
                .FirstOrDefault();

            if (target is null)
            {
                continue;
            }

            tower.RecordFire(tick);
            target.Health -= tower.Damage;
            Console.WriteLine($"[Attack] {tower.Name} hits {target.Name} for {tower.Damage}. ({Math.Max(target.Health, 0)} HP left)");

            if (target.Health <= 0)
            {
                target.IsActive = false;
                _fishTreats += target.Reward;
                Console.WriteLine($"[Defeat] {target.Name} defeated. +{target.Reward} fish treats.");
            }
        }
    }

    private void CleanupDefeated()
    {
        foreach (var enemy in _enemies.Where(e => !e.IsActive && e.Health <= 0))
        {
            enemy.Position = -999;
        }
    }
}
