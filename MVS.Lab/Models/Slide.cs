using MVS.Lab.Models.Base;

namespace MVS.Lab.Models
{
    public class Slide:BaseEntity
    {
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
    }
}
