namespace EventBus;

internal static class Program
{
    private static void Main()
    {
        var bus = new EventBus();
        bus.Subscribe("EnemyKilled", LogSystem);
        bus.Subscribe("EnemyKilled", UISystem);
        bus.Subscribe("ItemPicked", LogSystem);
        bus.Subscribe("ItemPicked", SoundSystem);
        bus.Publish("EnemyKilled", "Гоблин повержен");
        bus.Publish("ItemPicked", "Поднят зелье здоровья");
        bus.Unsubscribe("EnemyKilled", LogSystem);
        bus.Publish("EnemyKilled", "Скелет повержен");
    }
    private static void LogSystem(string msg) => Console.WriteLine($"[Лог] {msg}");
    private static void UISystem(string msg) => Console.WriteLine($"[Интерфейс] {msg}");
    private static void SoundSystem(string msg) => Console.WriteLine($"[Звук] {msg}");
}

internal class EventBus
{
    private readonly Dictionary<string, Action<string>?> handlers = [];
    public void Subscribe(string eventName, Action<string> handler)
    {
        handlers.TryGetValue(eventName, out var current);
        handlers[eventName] = current + handler;
    }
    public void Unsubscribe(string eventName, Action<string> handler)
    {
        if (handlers.TryGetValue(eventName, out var current)) handlers[eventName] = current - handler;
    }
    public void Publish(string eventName, string data)
    {
        if (handlers.TryGetValue(eventName, out var current)) current?.Invoke(data);
    }
}
