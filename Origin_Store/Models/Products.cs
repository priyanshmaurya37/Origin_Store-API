using System.ComponentModel.DataAnnotations;

namespace Origin_Store.Models
{
    public class Products
    {
        [Key]

        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string category { get; set; }
        public string price { get; set; }
        public int quantity { get; set; }
        public string? image { get; set; }
        public string? imageid { get; set; }
        public DateTime DateTime {  get; set; } = DateTime.Now;
    }
}
