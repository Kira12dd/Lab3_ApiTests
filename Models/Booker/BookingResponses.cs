using System.Text.Json.Serialization;

namespace Lab3_ApiTests.Models.Booker
{
    public class BookingCreatedResponse
    {
        [JsonPropertyName("bookingid")]
        public int BookingId { get; set; }

        [JsonPropertyName("booking")]
        public Booking Booking { get; set; } = new();
    }

    public class BookingIdItem
    {
        [JsonPropertyName("bookingid")]
        public int BookingId { get; set; }
    }
}