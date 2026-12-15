using Lab3_ApiTests.Config;
using Lab3_ApiTests.Models.Booker;
using RestSharp;

namespace Lab3_ApiTests.Clients
{
    public class BookerApiClient
    {
        private readonly RestClient _client = new(ApiSettings.BookerBaseUrl);

        public RestResponse Ping()
        {
            return _client.Execute(CreateRequest("ping", Method.Get));
        }

        public RestResponse<AuthResponse> CreateToken(string username, string password)
        {
            var request = CreateRequest("auth", Method.Post);
            request.AddJsonBody(new AuthRequest { Username = username, Password = password });
            return _client.Execute<AuthResponse>(request);
        }

        public RestResponse<List<BookingIdItem>> GetBookingIds()
        {
            return _client.Execute<List<BookingIdItem>>(CreateRequest("booking", Method.Get));
        }

        public RestResponse<Booking> GetBooking(int id)
        {
            return _client.Execute<Booking>(CreateRequest($"booking/{id}", Method.Get));
        }

        public RestResponse<BookingCreatedResponse> CreateBooking(Booking booking)
        {
            var request = CreateRequest("booking", Method.Post);
            request.AddJsonBody(booking);
            return _client.Execute<BookingCreatedResponse>(request);
        }

        public RestResponse<Booking> UpdateBooking(int id, Booking booking, string? token)
        {
            var request = CreateRequest($"booking/{id}", Method.Put);
            request.AddJsonBody(booking);
            AddToken(request, token);
            return _client.Execute<Booking>(request);
        }

        public RestResponse<Booking> PartialUpdateBooking(int id, BookingPatch patch, string? token)
        {
            var request = CreateRequest($"booking/{id}", Method.Patch);
            request.AddJsonBody(patch);
            AddToken(request, token);
            return _client.Execute<Booking>(request);
        }

        public RestResponse DeleteBooking(int id, string? token)
        {
            var request = CreateRequest($"booking/{id}", Method.Delete);
            AddToken(request, token);
            return _client.Execute(request);
        }

        private static RestRequest CreateRequest(string resource, Method method)
        {
            var request = new RestRequest(resource, method);
            request.AddHeader("Accept", "application/json");
            return request;
        }

        private static void AddToken(RestRequest request, string? token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                request.AddHeader("Cookie", $"token={token}");
            }
        }
    }
}