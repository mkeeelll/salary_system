using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LB12.Models;

public partial class Order
{
    public int IdOrders { get; set; }

    [Display(Name = "Дата заказа")]
    public DateOnly OrderDate { get; set; }

    [Display(Name = "Объем продаж")]
    public int AmountSales { get; set; }

    [Display(Name = "Статус документа")]
    public int? IdStatusDocument { get; set; }

    [Display(Name = "Статус документа")]
    [ValidateNever]
    public virtual StatusDocument? IdStatusDocumentNavigation { get; set; }
}
