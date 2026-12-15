using Lab3_ApiTests.Clients;
using Lab3_ApiTests.Models.Cataas;

namespace Lab3_ApiTests.Support
{
    public class CataasContext
    {
        public CataasApiClient Api { get; } = new();

        public Cat? Cat { get; set; }
        public List<Cat> Cats { get; set; } = new();
        public List<string> Tags { get; set; } = new();
    }
}
