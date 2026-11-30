namespace Achievements;

internal static class Program
{
    private static void Main()
    {
        var player = new Player("Мира");
        var achievements = new AchievementSystem();
        player.StatChanged += achievements.Check;
        player.AddKill();
        for (int i = 0; i < 9; i++) player.AddKill();
        player.AddGold(150);
        Console.WriteLine("Открытые достижения: " + string.Join(", ", achievements.Unlocked));
    }
}

internal class Player(string name)
{
    public string Name { get; } = name;
    public int Kills { get; private set; }
    public int Gold { get; private set; }
    public event Action<string, int>? StatChanged;
    public void AddKill()
    {
        Kills++;
        StatChanged?.Invoke("Kills", Kills);
    }
    public void AddGold(int amount)
    {
        Gold += amount;
        StatChanged?.Invoke("Gold", Gold);
    }
}

internal class AchievementSystem
{
    public List<string> Unlocked { get; } = [];
    public void Check(string stat, int value)
    {
        if (stat == "Kills" && value >= 1) Unlock("Первая кровь");
        if (stat == "Kills" && value >= 10) Unlock("Охотник");
        if (stat == "Gold" && value >= 100) Unlock("Богач");
    }
    private void Unlock(string achievement)
    {
        if (Unlocked.Contains(achievement)) return;
        Unlocked.Add(achievement);
        Console.WriteLine($"Достижение разблокировано: {achievement}");
    }
}
