using System.ComponentModel.DataAnnotations;

namespace Popa_George_Eduard_Lab2.Models
{
    public class Authors
    {
        public int ID { get; set; }
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;
        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }
        [ScaffoldColumn(false)]
        public ICollection<Book>? Books { get; set; }
    }
}
