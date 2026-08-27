using System;
using System.Collections.Generic;

namespace Damaz.Models;

public partial class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? IconUrl { get; set; }

    // --- Alt və Ata Kateqoriya Məntiqi ---
    public int? ParentCategoryId { get; set; }

    public virtual Category? ParentCategory { get; set; }

    public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>();

    // --- Mövcud Elanlar Əlaqəsi ---
    public virtual ICollection<Listing> Listings { get; set; } = new List<Listing>();
}