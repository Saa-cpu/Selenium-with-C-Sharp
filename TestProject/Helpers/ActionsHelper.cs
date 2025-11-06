using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.Helpers
{
    public static class ActionsHelper
    {
        public static void HoverOverElement(IWebDriver driver, IWebElement element)
        {
            Actions actions = new Actions(driver);
            actions.MoveToElement(element).Perform();
        }

        public static void DragAndDrop(IWebDriver driver, IWebElement source, IWebElement target)
        {
            Actions actions = new Actions(driver);
            actions.DragAndDrop(source, target).Perform();
        }

        public static void DoubleClick(IWebDriver driver, IWebElement element)
        {
            Actions actions = new Actions(driver);
            actions.DoubleClick(element).Perform();
        }

        //Implementation
        /*
        var menu = driver.FindElement(By.Id("menu"));
        ActionsHelper.HoverOverElement(driver, menu);
        */

    }
}
