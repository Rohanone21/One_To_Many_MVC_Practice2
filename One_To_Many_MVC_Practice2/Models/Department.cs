using System.ComponentModel.DataAnnotations;

namespace One_To_Many_MVC_Practice2.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }

        [Required]
        public string DepartmentName { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }

    }
}
