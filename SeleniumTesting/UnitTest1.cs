using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;

namespace SeleniumTests
{
    public class FrontendTests1
    {
        [TestCaseOrderer("ViruVarvid_Testing.PriorityOrderer", "ViruVarvid.Testing")]
        public class FrontendTest1
        {
            [Fact, Order(1)]
            public void test()
            {
                IWebDriver driver = new FirefoxDriver();
                driver.Url = "http://localhost:5173/";
                Thread.Sleep(200);

                IWebElement navigateToServices = driver.FindElement(By.Id("RL_Services"));
                navigateToServices.Click();

                IWebElement navigateToCreateService = driver.FindElement(By.Id("createService"));
                navigateToCreateService.Click();

                IWebElement inputName = driver.FindElement(By.Id("serviceName"));
                inputName.SendKeys("Volvo service");

                IWebElement inputPrice = driver.FindElement(By.Id("price"));
                inputPrice.SendKeys("100000");

                IWebElement inputCategory = driver.FindElement(By.Id("category"));
                inputCategory.SendKeys("Automobile");

                IWebElement inputDescription = driver.FindElement(By.Id("description"));
                inputDescription.SendKeys("clean volvo car");

                IWebElement navigateToSaveButton = driver.FindElement(By.Id("saveService"));
                navigateToSaveButton.Click();


            }

        }
    }
}