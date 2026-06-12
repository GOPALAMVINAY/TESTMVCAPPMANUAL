using System;
using System.Collections.Generic;

namespace TESTMVCAPPMANUAL.Models;

public partial class EmpTable
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Mobile { get; set; }

    public string City { get; set; } = null!;
}
