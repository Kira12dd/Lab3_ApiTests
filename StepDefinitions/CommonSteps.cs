using Lab3_ApiTests.Support;
using TechTalk.SpecFlow;

namespace Lab3_ApiTests.StepDefinitions
{
    [Binding]
    public class CommonSteps
    {
        private readonly ResponseContext _response;

        public CommonSteps(ResponseContext response)
        {
            _response = response;
        }

        [Then(@"the response status code should be (\d+)")]
        public void ThenTheResponseStatusCodeShouldBe(int expectedCode)
        {
            var response = _response.GetLast();

            Assert.That((int)response.StatusCode, Is.EqualTo(expectedCode),
                $"Очікувався статус {expectedCode}, отримано {(int)response.StatusCode}. " +
                $"Тіло відповіді: {response.Content}");
        }
    }
}