namespace DamagePipeline;

internal static class Program
{
    private static void Main()
    {
        var processor = new DamageProcessor();
        processor.AddModifier(dmg => dmg * 2.0f);
        processor.AddModifier(dmg => dmg - 10.0f);
        processor.AddModifier(dmg => Math.Max(1.0f, dmg * 0.5f));
        Console.WriteLine($"Урон с защитой от огня: {processor.Process(30.0f)}");
        processor.RemoveLastModifier();
        Console.WriteLine($"Урон без защиты от огня: {processor.Process(30.0f)}");
    }
}

internal class DamageProcessor
{
    private readonly List<Func<float, float>> modifiers = [];
    public void AddModifier(Func<float, float> modifier) => modifiers.Add(modifier);
    public void RemoveLastModifier()
    {
        if (modifiers.Count > 0) modifiers.RemoveAt(modifiers.Count - 1);
    }
    public float Process(float baseDamage)
    {
        foreach (var modifier in modifiers) baseDamage = modifier(baseDamage);
        return baseDamage;
    }
}
