using Lab3_ApiTests.Clients;
using Lab3_ApiTests.Models.Booker;

namespace Lab3_ApiTests.Support
{
    public class BookerContext
    {
        public BookerApiClient Api { get; } = new();

        public string? Token { get; set; }
        public int BookingId { get; set; }

        public Booking? ExpectedBooking { get; set; }       
        public Booking? ReturnedBooking { get; set; }          
        public BookingCreatedResponse? CreatedResponse { get; set; }
        public List<BookingIdItem> BookingIds { get; set; } = new();
    }
}