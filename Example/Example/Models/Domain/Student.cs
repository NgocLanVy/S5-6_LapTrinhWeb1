using System;
using System.Collections.Generic;

namespace Example.Models.Domain;

public partial class Student
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public DateTime? Birth { get; set; }

    public bool? Gender { get; set; }

    public string? ImgUrl { get; set; }

    public string? Mssv { get; set; }

    public string? Description { get; set; }
}
