using System.ComponentModel.DataAnnotations;

namespace Origin_Store.Models
{
    public class Registion
    {
        [Key]
        public int id { get; set; }
        public string? name { get; set; }
        public string? mobile {  get; set; }
        public string? email { get; set; }
        public string? password {  get; set; }
        //public DateTime date { get; set; }= DateTime.Now;

    }
}
