using System;
using System.Collections.Generic;

namespace TESTMVCAPPMANUAL.Models;

public partial class Studtable
{
    public int Id { get; set; }

    public string Studname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool Gender { get; set; }

    public long Mobile { get; set; }

    public int? Fkcourseid { get; set; }

    public string State { get; set; } = null!;

    public string? City { get; set; }

    public string? Address { get; set; }

    public DateOnly? Dob { get; set; }

    public virtual Coursemaster? Fkcourse { get; set; }
}
