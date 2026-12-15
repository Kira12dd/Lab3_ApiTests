using RestSharp;

namespace Lab3_ApiTests.Support
{
    public class ResponseContext
    {
        public RestResponse? LastResponse { get; set; }

        public RestResponse GetLast()
        {
            return LastResponse ?? throw new InvalidOperationException(
                "Запит ще не виконано: перед перевіркою відповіді потрібен крок When.");
        }
    }
}