using System;
using System.Collections.Generic;

namespace Homework11;

public interface IItem<T>
{
    T Id { get; }
    string Name { get; }
}

public class Weapon : IItem<int>
{
    public int Id { get; }
    public string Name { get; }
    public int Damage { get; }

    public Weapon(int id, string name, int damage)
    {
        Id = id;
        Name = name;
        Damage = damage;
    }
}

public class QuestItem : IItem<string>
{
    public string Id { get; }
    public string Name { get; }

    public QuestItem(string id, string name)
    {
        Id = id;
        Name = name;
    }
}

// 1.2. where T : IItem<I> требует, чтобы предмет реализовывал IItem<I>.
// Благодаря этому хранилище может читать Id типа I и свойство Name у каждого предмета.
// where I : notnull требует ненулевой тип идентификатора. С включёнными nullable-аннотациями
// тип вроде string? или int? вызовет предупреждение компилятора. Без этого ограничения
// такие типы допустимы. Если Id ссылочного типа окажется null, вызов Id.Equals(id)
// выбросит NullReferenceException. Само ограничение проверяется при компиляции.
public class Storage<T, I> where T : IItem<I> where I : notnull
{
    private List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    public T? FindById(I id)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].Id.Equals(id))
                return _items[i];
        }

        return default;
    }

    public List<T> FindAll(Predicate<T> condition)
    {
        List<T> result = new();
        foreach (var item in _items)
        {
            if (condition(item))
                result.Add(item);
        }

        return result;
    }
}

internal static class Inventory
{
    public static void Run()
    {
        Storage<Weapon, int> armory = new();
        armory.Add(new Weapon(1, "Меч", 25));
        armory.Add(new Weapon(2, "Лук", 15));
        armory.Add(new Weapon(3, "Посох", 30));

        Weapon? found = armory.FindById(2);
        Console.WriteLine(found?.Name); // 1.1. Строка 1 выведет «Лук».

        var strong = armory.FindAll(w => w.Damage > 20);
        Console.WriteLine(strong.Count); // 1.1. Строка 2 выведет 2. Урон меча и посоха больше 20.

        Storage<QuestItem, string> questBag = new();
        questBag.Add(new QuestItem("key_01", "Ржавый ключ"));
        questBag.Add(new QuestItem("gem_02", "Рубин дракона"));

        QuestItem? gem = questBag.FindById("gem_02");
        Console.WriteLine(gem?.Name); // 1.1. Строка 3 выведет «Рубин дракона».

        // 1.3. Storage<string, int> names = new();
        // Компилятор выдаст CS0311, поскольку string не реализует IItem<int>.
    }
}
