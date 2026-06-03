using System;
using System.Collections.Generic;

namespace v1.Models
{
    public partial class Department
    {
        public Department()
        {
            Employees = new HashSet<Employee>();
        }

        public string Id { get; set; } = null!;
        public string? Name { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }
    }
}
