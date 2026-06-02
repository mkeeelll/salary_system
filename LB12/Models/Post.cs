using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LB12.Models;

public partial class Post
{
    public int IdPost { get; set; }

    [Display(Name = "Наименование")]
    public string NamePost { get; set; } = null!;

    [Display(Name = "Уровень доступа")]
    public int LevelAccess { get; set; }

    [Display(Name = "Должность")]
    [ValidateNever]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
