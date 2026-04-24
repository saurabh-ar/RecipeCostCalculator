using System;
using System.Collections.Generic;

namespace RecipeCostCalculator.Models;

public partial class Ingredient
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal CostPerUnit { get; set; }

    public int UnitId { get; set; }

    public int CurrencyId { get; set; }

    public virtual Currency Currency { get; set; } = null!;

    public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();

    public virtual Unit Unit { get; set; } = null!;
}
