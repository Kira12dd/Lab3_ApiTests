using Lab3_ApiTests.Config;
using Lab3_ApiTests.Models.Cataas;
using RestSharp;

namespace Lab3_ApiTests.Clients
{
    public class CataasApiClient
    {
        private readonly RestClient _client = new(new RestClientOptions(ApiSettings.CataasBaseUrl)
        {
            Timeout = TimeSpan.FromSeconds(30)
        });

        public RestResponse<Cat> GetRandomCat()
        {
            var request = new RestRequest("cat", Method.Get);
            request.AddQueryParameter("json", "true");
            return _client.Execute<Cat>(request);
        }

        public RestResponse<Cat> GetCatByTag(string tag)
        {
            var request = new RestRequest($"cat/{tag}", Method.Get);
            request.AddQueryParameter("json", "true");
            return _client.Execute<Cat>(request);
        }

        public RestResponse<List<Cat>> GetCats(int limit)
        {
            var request = new RestRequest("api/cats", Method.Get);
            request.AddQueryParameter("limit", limit.ToString());
            return _client.Execute<List<Cat>>(request);
        }

        public RestResponse<List<string>> GetTags()
        {
            return _client.Execute<List<string>>(new RestRequest("api/tags", Method.Get));
        }

        public RestResponse GetNonExistingCat()
        {
            return _client.Execute(new RestRequest("cat/this-cat-does-not-exist-000", Method.Get));
        }
    }
}
