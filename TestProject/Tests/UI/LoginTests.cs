using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject.Core;
using TestProject.Pages;

namespace TestProject.Tests.UI
{
    [TestFixture]
    public class LoginTests : TestBase
    {
        [Test]
        public void VerifyLogin()
        {
            var loginPage = new LoginPage(driver);

            loginPage.EnterUsername("student");
            loginPage.EnterPassword("Password123");
            loginPage.ClickLogin();
        }

        [Test]
        public void VerifyInvalidLogin()
        {
            var loginPage = new LoginPage(driver);

            loginPage.EnterUsername("11"); //Invalid username
            loginPage.EnterPassword("saa"); //Invalid password
            loginPage.ClickLogin();

            string errorMsg = loginPage.GetErrorMessage();
            Console.WriteLine(errorMsg);

            Assert.That(errorMsg, Is.EqualTo("Your username is invalid!"), "Error message should display for invalid login.");

        }
    }
}
