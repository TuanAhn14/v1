using System;
using System.Collections.Generic;

namespace v1.Models
{
    public partial class Employee
    {
        public string Code { get; set; } = null!;
        public string? FullName { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? DepartmentId { get; set; }

        public virtual Department? Department { get; set; }
    }
}
