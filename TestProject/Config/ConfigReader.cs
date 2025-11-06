using Microsoft.Extensions.Configuration;
using System.IO;

namespace TestProject.Config
{
    public static class ConfigReader
    {
        private static readonly IConfigurationRoot configuration;

        static ConfigReader()
        {
            configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("Config/appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        public static string Get(string key)
        {
            return configuration[key];
        }
    }
}
