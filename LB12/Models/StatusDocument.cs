using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LB12.Models;

public partial class StatusDocument
{
    public int IdStatusDocument { get; set; }

    [Display(Name = "Наименование")]
    public string NameStatus { get; set; } = null!;

    [ValidateNever]
    public virtual ICollection<BillingSlip> BillingSlips { get; set; } = new List<BillingSlip>();

    [ValidateNever]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [ValidateNever]
    public virtual ICollection<TrackingCard> TrackingCards { get; set; } = new List<TrackingCard>();
}
