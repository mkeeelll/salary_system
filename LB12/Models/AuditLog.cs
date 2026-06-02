using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LB12.Models;

public partial class AuditLog
{
    public int IdAudit { get; set; }

    [Display(Name = "Сотрудник")]
    public int IdEmployee { get; set; }

    [Display(Name = "Действие")]
    public string Action { get; set; } = null!;

    [Display(Name = "Название таблицы")]
    public string TableName { get; set; } = null!;

    [Display(Name = "Дата и время")]
    public DateTime DateTime { get; set; }

    [Display(Name = "Сотрудник")]
    [ValidateNever]
    public virtual Employee IdEmployeeNavigation { get; set; } = null!;
}
