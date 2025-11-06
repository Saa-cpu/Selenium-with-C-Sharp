using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.Helpers
{
    public static class FileHelper
    {
        public static bool FileExists(string path) => File.Exists(path);

        public static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
                File.Delete(path);
        }

        //Implementation
        /*
        IWebElement uploadInput = driver.FindElement(By.Id("fileUpload"));
        uploadInput.SendKeys(@"C:\TestFiles\example.pdf");
        */
    }
}
