using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject.Config;

namespace TestProject.Core
{
    public static class RestClientFactory
    {
        public static RestClient CreateClient()
        {
            var baseUrl = ConfigReader.Get("ApiSettings:BaseUrl");

            var client = new RestClient(baseUrl);

            return client;
        }
    }
}
