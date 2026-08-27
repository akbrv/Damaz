using System;
using System.Collections.Generic;

namespace Damaz.Models;

public partial class Breed
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Listing> Listings { get; set; } = new List<Listing>();
}
