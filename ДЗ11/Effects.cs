using System;
using System.Collections.Generic;

namespace Homework11;

public abstract class GameEffect
{
    public abstract string Description { get; }
    public abstract void Apply();
}

public class DamageEffect : GameEffect
{
    public int Amount { get; }
    public override string Description => $"Урон {Amount}";

    public DamageEffect() : this(0) { } // 2.3. Добавил открытый конструктор без параметров с уроном 0.

    public DamageEffect(int amount) => Amount = amount;

    public override void Apply()
    {
        Console.WriteLine($"Нанесён урон: {Amount}");
    }
}

public class HealEffect : GameEffect
{
    public int Amount { get; }
    public override string Description => $"Лечение {Amount}";

    public HealEffect() : this(0) { } // 2.4. Добавил открытый конструктор без параметров с лечением 0.

    public HealEffect(int amount) => Amount = amount;

    public override void Apply()
    {
        Console.WriteLine($"Восстановлено: {Amount}");
    }
}

// 2.1. Ограничение GameEffect даёт доступ к Apply() и Description у объектов типа T.
// Ограничение new() требует открытый конструктор без параметров и позволяет вызвать new T().
public class EffectApplier<T> where T : GameEffect, new() // Заполнил пропуск 1.
{
    private List<T> _effects = new();

    public T CreateAndAdd()
    {
        T effect = new T(); // 2.2. Заполнил пропуск 2.
        _effects.Add(effect);
        return effect;
    }

    public void ApplyAll()
    {
        foreach (var effect in _effects)
        {
            effect.Apply();
        }
    }

    public List<string> GetDescriptions()
    {
        List<string> result = new();
        foreach (var effect in _effects)
        {
            result.Add(effect.Description);
        }
        return result;
    }
}

internal static class Effects
{
    public static void Run()
    {
        // 2.3. В исходном коде EffectApplier<DamageEffect> вызывает ошибку CS0310.
        // Конструктор DamageEffect(int amount) не удовлетворяет ограничению new().
        // После добавления конструктора без параметров и исправления остальных ошибок
        // строка 1 выведет «Нанесён урон: 0».
        EffectApplier<DamageEffect> damageApplier = new();
        DamageEffect d = damageApplier.CreateAndAdd();
        damageApplier.ApplyAll(); // Строка 1

        // 2.4. В исходном коде HealEffect тоже имеет только конструктор с параметром,
        // поэтому EffectApplier<HealEffect> вызывает ошибку CS0310.
        // После исправлений строка 2 выведет 2, потому что добавлены два эффекта.
        EffectApplier<HealEffect> healApplier = new();
        healApplier.CreateAndAdd();
        healApplier.CreateAndAdd();
        var descs = healApplier.GetDescriptions();
        Console.WriteLine(descs.Count); // Строка 2

        // 2.5. Строка 3 вызывает ошибку CS0310. Ограничение new() требует неабстрактный
        // тип, так как new T() создаёт объект, а создать экземпляр GameEffect нельзя.
        // EffectApplier<GameEffect> genericApplier = new(); // Строка 3
    }
}
