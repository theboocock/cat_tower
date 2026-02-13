namespace CatTower;

public sealed class EnemyCat
{
    public const int BasePosition = 16;

    public required string Name { get; init; }
    public int Lane { get; init; }
    public int SpawnTick { get; init; }
    public int Speed { get; init; }
    public int Health { get; set; }
    public int Reward { get; init; }
    public int Position { get; set; }
    public bool IsActive { get; set; }

    public double DistractChance { get; init; }
    public int DistractDurationTicks { get; init; }
    public bool IsDistracted { get; private set; }

    private int _distractedTicks;

    public static EnemyCat CreateStray(int lane, int spawnTick) => new()
    {
        Name = "Stray Cat Raider",
        Lane = lane,
        SpawnTick = spawnTick,
        Speed = 1,
        Health = 4,
        Reward = 2,
        Position = 0,
        IsActive = false,
        DistractChance = 0.18,
        DistractDurationTicks = 1
    };

    public static EnemyCat CreateNinja(int lane, int spawnTick) => new()
    {
        Name = "Ninja Cat",
        Lane = lane,
        SpawnTick = spawnTick,
        Speed = 2,
        Health = 3,
        Reward = 3,
        Position = 0,
        IsActive = false,
        DistractChance = 0.08,
        DistractDurationTicks = 1
    };

    public void TickBehavior(Random random)
    {
        if (_distractedTicks > 0)
        {
            _distractedTicks--;
            IsDistracted = true;
            return;
        }

        IsDistracted = random.NextDouble() < DistractChance;
        if (IsDistracted)
        {
            _distractedTicks = DistractDurationTicks;
        }
    }
}
