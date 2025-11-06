using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using NUnit.Framework;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.Core
{
    public class TestBase
    {
        protected IWebDriver driver;
        protected string baseUrl;
        protected IConfiguration config;

        [SetUp]
        public void SetUp()
        {
            var factory = new DriverFactory();
            driver = factory.CreateDriver();

            config = new ConfigurationBuilder().AddJsonFile("Config/appsettings.json").Build();

            baseUrl = config["baseUrl"] ?? throw new Exception("Base URL is not defined in appsettings.json");
            driver.Navigate().GoToUrl(baseUrl);
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}
