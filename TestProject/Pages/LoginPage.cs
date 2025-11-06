using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject.Helpers;

namespace TestProject.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;

        private By usernameField = By.Id("username");
        private By passwordField = By.Id("password");
        private By loginButton = By.Id("submit");

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void EnterUsername(string username)
        {
            WaitHelper.waitForElementVisible(driver, usernameField);
            driver.FindElement(usernameField).SendKeys(username);
        }

        public void EnterPassword(string password)
        {
            WaitHelper.waitForElementVisible(driver, passwordField);
            driver.FindElement(usernameField).SendKeys(password);
        }

        public void ClickLogin()
        {
            driver.FindElement(loginButton).Click();
        }

        public string GetErrorMessage()
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

            // Wait until the element is visible
            var errorElement = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("error")));

            // Optional: Wait until the text is not empty
            wait.Until(d => !string.IsNullOrEmpty(errorElement.Text));

            return errorElement.Text.Trim();
        }


    }
}
