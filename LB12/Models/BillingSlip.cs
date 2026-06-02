using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LB12.Models;

public partial class BillingSlip
{
    public int NumberBillingSlip { get; set; }

    [Display(Name = "Сотрудник")]
    public int IdEmployee { get; set; }

    [Display(Name = "Период расчета")]
    public int IdPeriod { get; set; }

    [Display(Name = "Дата расчета")]
    public DateOnly BillingDate { get; set; }

    [Display(Name = "Базовая оплата")]
    public decimal BasicPayment { get; set; }

    [Display(Name = "Комиссионные")]
    public decimal Commissions { get; set; }

    [Display(Name = "Статус документа")]
    public int? IdStatusDocument { get; set; }

    [Display(Name = "Сотрудник")]
    [ValidateNever]
    public virtual Employee IdEmployeeNavigation { get; set; } = null!;

    [Display(Name = "Период расчета")]
    [ValidateNever]
    public virtual BillingPeriod IdPeriodNavigation { get; set; } = null!;

    [Display(Name = "Статус документа")]
    [ValidateNever]
    public virtual StatusDocument? IdStatusDocumentNavigation { get; set; }
}
