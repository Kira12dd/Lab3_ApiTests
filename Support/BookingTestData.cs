using Lab3_ApiTests.Models.Booker;

namespace Lab3_ApiTests.Support
{
    public static class BookingTestData
    {
        public static Booking CreateBooking(string firstName, string lastName)
        {
            return new Booking
            {
                FirstName = firstName,
                LastName = lastName,
                TotalPrice = 150,
                DepositPaid = true,
                BookingDates = new BookingDates
                {
                    CheckIn = "2026-12-20",
                    CheckOut = "2026-12-27"
                },
                AdditionalNeeds = "Breakfast"
            };
        }
    }
}