using System;
using System.Collections.Generic;

namespace CRUD_DatabaseFirst.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Age { get; set; }

    public int Salary { get; set; }
}
