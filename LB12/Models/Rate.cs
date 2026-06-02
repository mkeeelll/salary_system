using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LB12.Models;

public partial class Rate
{
    public int IdRate { get; set; }

    [Display(Name = "Тип")]
    public string RateType { get; set; } = null!;

    [Display(Name = "Размер/ставка")]
    public int? RateSize { get; set; }

    [Display(Name = "Процент")]
    public decimal? PercentSize { get; set; }

    [Display(Name = "Тариф")]
    [ValidateNever]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
