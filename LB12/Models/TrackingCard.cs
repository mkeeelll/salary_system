using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LB12.Models;

public partial class TrackingCard
{
    public int IdTrackingCard { get; set; }

    [Display(Name = "Сотрудник")]
    public int IdEmployee { get; set; }

    [Display(Name = "Дата")]
    public DateOnly Date { get; set; }

    [Display(Name = "Время начала")]
    public TimeOnly TimeStart { get; set; }

    [Display(Name = "Время окончания")]
    public TimeOnly TimeEnd { get; set; }

    [Display(Name = "Статус документа")]
    public int? IdStatusDocument { get; set; }

    [Display(Name = "Сотрудник")]
    [ValidateNever]
    public virtual Employee IdEmployeeNavigation { get; set; } = null!;

    [Display(Name = "Статус документа")]
    [ValidateNever]
    public virtual StatusDocument? IdStatusDocumentNavigation { get; set; }
}
