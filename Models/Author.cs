using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;


namespace Gulei_Francesca_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }
        public ICollection<Book>? Books { get; set; }

        //[Display(Name = "Author")]
        //public string FullName => $"{FirstName} {LastName}";
    }
}
