using Lab3_ApiTests.Config;
using Lab3_ApiTests.Support;
using TechTalk.SpecFlow;

namespace Lab3_ApiTests.Hooks
{
    [Binding]
    public class BookerHooks
    {
        private readonly BookerContext _booker;

        public BookerHooks(BookerContext booker)
        {
            _booker = booker;
        }

        [AfterScenario("booker")]
        public void DeleteCreatedBooking()
        {
            if (_booker.BookingId == 0)
            {
                return;
            }

            var token = _booker.Token
                ?? _booker.Api.CreateToken(ApiSettings.BookerUsername, ApiSettings.BookerPassword).Data?.Token;

            _booker.Api.DeleteBooking(_booker.BookingId, token);
        }
    }
}