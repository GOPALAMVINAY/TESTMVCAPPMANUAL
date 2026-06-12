using System;
using System.Collections.Generic;

namespace TESTMVCAPPMANUAL.Models;

public partial class Coursemaster
{
    public int Id { get; set; }

    public string Coursename { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int Duration { get; set; }

    public string Modules { get; set; } = null!;

    public virtual ICollection<Studtable> Studtables { get; set; } = new List<Studtable>();
}
