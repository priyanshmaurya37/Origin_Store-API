using System.ComponentModel.DataAnnotations;

namespace Origin_Store.Models
{
    public class Admin
    {
        [Key]
        public int id { get; set; }

        public string firstname {  get; set; }
        public string lastname { get; set; }    
        public string email {  get; set; }
        public string password { get; set; }
        public DateTime createdate { get; set; } =DateTime.Now;
    }
}
