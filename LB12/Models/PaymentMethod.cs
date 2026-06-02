using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LB12.Models;

public partial class PaymentMethod
{
    public int IdPaymentMethod { get; set; }

    [Display(Name = "Наименование")]
    public string NameMethod { get; set; } = null!;

    [Display(Name = "Способ выплаты")]
    [ValidateNever]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
