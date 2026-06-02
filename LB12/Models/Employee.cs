using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LB12.Models;

public partial class Employee
{
    [Display(Name = "Сотрудник")]
    public int IdEmployee { get; set; }

    [Display(Name = "ФИО")]
    public string NameEmp { get; set; } = null!;

    [Display(Name = "Должность")]
    public int? IdPost { get; set; }

    [Display(Name = "Дата приема")]
    public DateOnly DateAdd { get; set; }

    [Display(Name = "Тариф")]
    public int? IdRate { get; set; }

    [Display(Name = "Способ выплаты")]
    public int? IdPaymentMeth { get; set; }

    [Display(Name = "Логин")]
    public string Login { get; set; } = null!;

    [Display(Name = "Пароль")]
    public string Password { get; set; } = null!;

    [Display(Name = "Способ выплаты")]
    [ValidateNever]
    public virtual PaymentMethod? IdPaymentMethNavigation { get; set; }

    [Display(Name = "Сотрудник")]
    [ValidateNever]
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    [Display(Name = "Сотрудник")]
    [ValidateNever]
    public virtual ICollection<BillingSlip> BillingSlips { get; set; } = new List<BillingSlip>();

    [Display(Name = "Должность")]
    [ValidateNever]
    public virtual Post? IdPostNavigation { get; set; }

    [Display(Name = "Тариф")]
    [ValidateNever]
    public virtual Rate? IdRateNavigation { get; set; }

    [Display(Name = "Сотрудник")]
    [ValidateNever]
    public virtual ICollection<TrackingCard> TrackingCards { get; set; } = new List<TrackingCard>();
}