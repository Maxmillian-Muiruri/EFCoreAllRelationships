using System.Text.Json.Serialization;

namespace EFCoreAllRelationships
{
    public class Product
    {
        public int id { get; set; }

        public string? Name { get; set; }

        public double Price { get; set; }

        [JsonIgnore]
        public Category Category { get; set; }


        public int CategoryId { get; set; }

        public Size Size { get; set; }

        public List<Color>? Colors { get; set; }
    }
}
