using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LB12.Models;

public partial class BillingPeriod
{
    public int IdPeriod { get; set; }

    [Display(Name = "Начало периода")]
    public DateOnly PeriodStart { get; set; }

    [Display(Name = "Конец периода")]
    public DateOnly PeriodEnd { get; set; }

    [Display(Name = "Тип периода")]
    public string PeriodType { get; set; } = null!;

    [ValidateNever]
    public virtual ICollection<BillingSlip> BillingSlips { get; set; } = new List<BillingSlip>();
}
