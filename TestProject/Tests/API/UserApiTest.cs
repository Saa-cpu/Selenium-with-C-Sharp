using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using TestProject.Config;
using TestProject.Core;
using TestProject.Models;

namespace TestProject.Tests.API
{
    [TestFixture]
    public class UserApiTest : TestBase
    {
        [Test]
        public void VerifyAuthorizedUserDetails()
        {
            var client = RestClientFactory.CreateClient();

            var boardId = ConfigReader.Get("Apisettings:BoardId");
            var key = ConfigReader.Get("Apisettings:Key");
            var token = ConfigReader.Get("Apisettings:Token");

            var request = new RestRequest($"boards/{boardId}",Method.Get);
            request.AddQueryParameter("key", key);
            request.AddQueryParameter("token", token);

            var response = client.Execute<BoardModel>(request);

            Assert.That(response.IsSuccessStatusCode, "API request should be successful");
           

        }
    }
}
