using System.ComponentModel.DataAnnotations.Schema;

namespace backEnd.Model
{
    [Table("products")]
    public class products
    {
        public int id { get; set; }
        [Column("product_code")]
        public string product_Code { get; set; } = string.Empty;
        [Column("created_at")]
        public DateTime created_At { get; set; }
    }
}
