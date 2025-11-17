using MVS.Lab.Models.Base;

namespace MVS.Lab.Models
{
    public class BookImage:BaseEntity
    {
        public string Image { get; set; }
        //public string Alt { get; set; }
        public bool? IsPrimary { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }
    }
    
    
}
