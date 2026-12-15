using Lab3_ApiTests.Models.Cataas;
using Lab3_ApiTests.Support;
using TechTalk.SpecFlow;

namespace Lab3_ApiTests.StepDefinitions
{
    [Binding]
    public class CataasSteps
    {
        private readonly CataasContext _cats;
        private readonly ResponseContext _response;

        public CataasSteps(CataasContext cats, ResponseContext response)
        {
            _cats = cats;
            _response = response;
        }

        [When(@"I request a random cat")]
        public void WhenIRequestARandomCat()
        {
            var response = _cats.Api.GetRandomCat();
            _response.LastResponse = response;
            _cats.Cat = response.Data;
        }

        [When(@"I request a random cat with tag ""([^""]*)""")]
        public void WhenIRequestARandomCatWithTag(string tag)
        {
            var response = _cats.Api.GetCatByTag(tag);
            _response.LastResponse = response;
            _cats.Cat = response.Data;
        }

        [When(@"I request (\d+) cats from the catalog")]
        public void WhenIRequestCatsFromTheCatalog(int limit)
        {
            var response = _cats.Api.GetCats(limit);
            _response.LastResponse = response;
            _cats.Cats = response.Data ?? new List<Cat>();
        }

        [When(@"I request the list of tags")]
        public void WhenIRequestTheListOfTags()
        {
            var response = _cats.Api.GetTags();
            _response.LastResponse = response;
            _cats.Tags = response.Data ?? new List<string>();
        }

        [When(@"I request a non-existing cat")]
        public void WhenIRequestANonExistingCat()
        {
            _response.LastResponse = _cats.Api.GetNonExistingCat();
        }


        [Then(@"the cat should have an id and an image mimetype")]
        public void ThenTheCatShouldHaveAnIdAndAnImageMimetype()
        {
            var cat = _cats.Cat ?? throw new AssertionException("Відповідь не вдалося розібрати як кота.");

            Assert.Multiple(() =>
            {
                Assert.That(cat.Id, Is.Not.Empty, "У кота немає id.");
                Assert.That(cat.MimeType, Does.StartWith("image/"));
            });
        }

        [Then(@"the cat should have the tag ""([^""]*)""")]
        public void ThenTheCatShouldHaveTheTag(string tag)
        {
            var cat = _cats.Cat ?? throw new AssertionException("Відповідь не вдалося розібрати як кота.");

            Assert.That(cat.Tags, Does.Contain(tag).IgnoreCase);
        }

        [Then(@"I should receive exactly (\d+) cats")]
        public void ThenIShouldReceiveExactlyCats(int count)
        {
            Assert.That(_cats.Cats, Has.Count.EqualTo(count));
        }

        [Then(@"the list of tags should contain ""([^""]*)""")]
        public void ThenTheListOfTagsShouldContain(string tag)
        {
            Assert.That(_cats.Tags, Does.Contain(tag).IgnoreCase);
        }
    }
}
