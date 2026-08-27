using System;
using System.Collections.Generic;

namespace Damaz.Models;

public partial class Listing
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public int CategoryId { get; set; }

    public int? BreedId { get; set; }

    public int CityId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    // Əlavə olunan sahə: Nişangah/Ərazi mətni (məs: "Gənclik m/s yaxınlığı")
    public string? AddressDetail { get; set; }

    public byte ListingType { get; set; }

    public decimal Price { get; set; }

    public byte Gender { get; set; }

    public int AgeValue { get; set; }

    public byte AgeUnit { get; set; }

    public bool IsVaccinated { get; set; }

    public bool HasPassport { get; set; }

    public int ViewCount { get; set; } = 0;

    public byte Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Breed? Breed { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual City City { get; set; } = null!;

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual ICollection<ListingImage> ListingImages { get; set; } = new List<ListingImage>();

    public virtual User User { get; set; } = null!;
}