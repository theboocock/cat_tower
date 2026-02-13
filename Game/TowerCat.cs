namespace CatTower;

public sealed class TowerCat
{
    public string Name { get; }
    public int Lane { get; }
    public int Range { get; }
    public int Damage { get; }

    private readonly int _cooldownTicks;
    private int _lastFireTick = int.MinValue;

    public TowerCat(string name, int lane, int range, int damage, int cooldownTicks)
    {
        Name = name;
        Lane = lane;
        Range = range;
        Damage = damage;
        _cooldownTicks = cooldownTicks;
    }

    public bool ReadyToFire(int currentTick) => currentTick - _lastFireTick >= _cooldownTicks;

    public void RecordFire(int currentTick) => _lastFireTick = currentTick;
}
