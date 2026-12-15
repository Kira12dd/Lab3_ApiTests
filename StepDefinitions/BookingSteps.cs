using System.Net;
using Lab3_ApiTests.Config;
using Lab3_ApiTests.Models.Booker;
using Lab3_ApiTests.Support;
using TechTalk.SpecFlow;

namespace Lab3_ApiTests.StepDefinitions
{
    [Binding]
    public class BookingSteps
    {
        private readonly BookerContext _booker;
        private readonly ResponseContext _response;

        public BookingSteps(BookerContext booker, ResponseContext response)
        {
            _booker = booker;
            _response = response;
        }


        [Given(@"the Restful Booker API is available")]
        public void GivenTheApiIsAvailable()
        {
            var response = _booker.Api.Ping();

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created),
                $"API недоступне. Статус: {response.StatusCode}, помилка: {response.ErrorMessage}");
        }

        [Given(@"I am authorized as admin")]
        public void GivenIAmAuthorizedAsAdmin()
        {
            var response = _booker.Api.CreateToken(ApiSettings.BookerUsername, ApiSettings.BookerPassword);

            Assert.That(response.Data?.Token, Is.Not.Null.And.Not.Empty,
                $"Токен не отримано. Відповідь: {response.Content}");

            _booker.Token = response.Data!.Token;
        }

        [Given(@"a booking exists for ""([^""]*)"" ""([^""]*)""")]
        public void GivenABookingExists(string firstName, string lastName)
        {
            CreateBooking(firstName, lastName);

            Assert.That(_response.GetLast().StatusCode, Is.EqualTo(HttpStatusCode.OK),
                "Передумову не виконано: бронювання не створено.");
        }

        [When(@"I create a new booking for ""([^""]*)"" ""([^""]*)""")]
        public void WhenICreateANewBooking(string firstName, string lastName)
        {
            CreateBooking(firstName, lastName);
        }

        [When(@"I request the booking by its id")]
        public void WhenIRequestTheBookingByItsId()
        {
            GetBooking(_booker.BookingId);
        }

        [When(@"I request a booking with id (\d+)")]
        public void WhenIRequestABookingWithId(int id)
        {
            GetBooking(id);
        }

        [When(@"I request the list of all bookings")]
        public void WhenIRequestTheListOfAllBookings()
        {
            var response = _booker.Api.GetBookingIds();

            _response.LastResponse = response;
            _booker.BookingIds = response.Data ?? new List<BookingIdItem>();
        }

        [When(@"I update the booking with first name ""([^""]*)"" and last name ""([^""]*)""")]
        public void WhenIUpdateTheBooking(string firstName, string lastName)
        {
            var updated = BookingTestData.CreateBooking(firstName, lastName);
            updated.TotalPrice = 999;           
            updated.AdditionalNeeds = "Dinner";

            var response = _booker.Api.UpdateBooking(_booker.BookingId, updated, _booker.Token);

            _response.LastResponse = response;
            _booker.ExpectedBooking = updated;
            _booker.ReturnedBooking = response.Data;
        }

        [When(@"I update the booking without authorization")]
        public void WhenIUpdateTheBookingWithoutAuthorization()
        {
            var updated = BookingTestData.CreateBooking("Hacker", "Anonymous");

            _response.LastResponse = _booker.Api.UpdateBooking(_booker.BookingId, updated, null);
        }

        [When(@"I change only the last name of the booking to ""([^""]*)""")]
        public void WhenIChangeOnlyTheLastNameOfTheBookingTo(string lastName)
        {
            var expected = _booker.ExpectedBooking
                ?? throw new InvalidOperationException("Спочатку потрібно створити бронювання.");

            expected.LastName = lastName;     

            var response = _booker.Api.PartialUpdateBooking(
                _booker.BookingId, new BookingPatch { LastName = lastName }, _booker.Token);

            _response.LastResponse = response;
            _booker.ReturnedBooking = response.Data;
        }

        [When(@"I delete the booking")]
        public void WhenIDeleteTheBooking()
        {
            _response.LastResponse = _booker.Api.DeleteBooking(_booker.BookingId, _booker.Token);
        }

        [When(@"I delete the booking without authorization")]
        public void WhenIDeleteTheBookingWithoutAuthorization()
        {
            _response.LastResponse = _booker.Api.DeleteBooking(_booker.BookingId, null);
        }

        [Then(@"the response should contain a booking id")]
        public void ThenTheResponseShouldContainABookingId()
        {
            var created = _booker.CreatedResponse
                ?? throw new AssertionException("Відповідь не містить даних про створене бронювання.");

            Assert.That(created.BookingId, Is.GreaterThan(0), "bookingid має бути додатним числом.");
        }

        [Then(@"the returned booking should match the expected data")]
        public void ThenTheReturnedBookingShouldMatchTheExpectedData()
        {
            var expected = _booker.ExpectedBooking
                ?? throw new InvalidOperationException("Немає очікуваних даних для порівняння.");
            var actual = _booker.ReturnedBooking
                ?? throw new AssertionException(
                    $"Сервер не повернув бронювання. Відповідь: {_response.GetLast().Content}");

            Assert.Multiple(() =>
            {
                Assert.That(actual.FirstName, Is.EqualTo(expected.FirstName), "firstname");
                Assert.That(actual.LastName, Is.EqualTo(expected.LastName), "lastname");
                Assert.That(actual.TotalPrice, Is.EqualTo(expected.TotalPrice), "totalprice");
                Assert.That(actual.DepositPaid, Is.EqualTo(expected.DepositPaid), "depositpaid");
                Assert.That(actual.BookingDates.CheckIn, Is.EqualTo(expected.BookingDates.CheckIn), "checkin");
                Assert.That(actual.BookingDates.CheckOut, Is.EqualTo(expected.BookingDates.CheckOut), "checkout");
                Assert.That(actual.AdditionalNeeds, Is.EqualTo(expected.AdditionalNeeds), "additionalneeds");
            });
        }

        [Then(@"the list of bookings should contain my booking")]
        public void ThenTheListOfBookingsShouldContainMyBooking()
        {
            var ids = _booker.BookingIds.Select(item => item.BookingId);

            Assert.That(ids, Does.Contain(_booker.BookingId),
                $"У списку немає бронювання з id {_booker.BookingId}.");
        }

        [Then(@"the booking should no longer exist")]
        public void ThenTheBookingShouldNoLongerExist()
        {
            var response = _booker.Api.GetBooking(_booker.BookingId);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound),
                "Бронювання мало зникнути після видалення.");
        }

        [Then(@"the booking should still exist")]
        public void ThenTheBookingShouldStillExist()
        {
            var response = _booker.Api.GetBooking(_booker.BookingId);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK),
                "Бронювання мало лишитися, бо видалення було без авторизації.");
        }


        private void CreateBooking(string firstName, string lastName)
        {
            var booking = BookingTestData.CreateBooking(firstName, lastName);
            var response = _booker.Api.CreateBooking(booking);

            _response.LastResponse = response;
            _booker.ExpectedBooking = booking;
            _booker.CreatedResponse = response.Data;
            _booker.ReturnedBooking = response.Data?.Booking;
            _booker.BookingId = response.Data?.BookingId ?? 0;
        }

        private void GetBooking(int id)
        {
            var response = _booker.Api.GetBooking(id);

            _response.LastResponse = response;
            _booker.ReturnedBooking = response.Data;
        }
    }
}