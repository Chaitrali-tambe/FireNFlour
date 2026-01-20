using FireNFlour.Models;

namespace FireNFlour.Services;

public static class PizzaService
{
    static List<Pizza> _pizza { get; }

    static PizzaService()
    {
        _pizza = new List<Pizza>
        {
            new Pizza {Id=1, Name="Farm House", IsGlutenFree=true },
            new Pizza {Id=2, Name="Chicken Makhani", IsGlutenFree=false },
            new Pizza {Id=3, Name="Peppy Paneer", IsGlutenFree=true }
        };

    }

    public static List<Pizza> GetAll() => _pizza;
    
    public static Pizza? GetById(int id) => _pizza.FirstOrDefault(p=> p.Id == id);

    public static void Add(Pizza pizza)
    {
        int lastId = _pizza.Last().Id;
        pizza.Id = lastId++;
        _pizza.Add(pizza);
    }

    public static void Delete(int id)
    {
        var pizza = GetById(id);
        if(pizza is null)
            return;
        
        _pizza.Remove(pizza);
    }

    public static void Update(Pizza pizza)
    {
        var index = _pizza.FindIndex(p =>p.Id == pizza.Id);

        if(pizza is null)
            return;
        
        _pizza[index] = pizza;
    }
}

//https://learn.microsoft.com/en-us/training/modules/build-web-api-aspnet-core/5-exercise-add-data-store continue...