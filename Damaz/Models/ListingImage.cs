using System;
using System.Collections.Generic;

namespace Damaz.Models;

public partial class ListingImage
{
    public Guid Id { get; set; }

    public Guid ListingId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public bool IsMain { get; set; }

    public virtual Listing Listing { get; set; } = null!;
}
