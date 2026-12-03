using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace SeleniumTests
{
    // Teine test kasutab esimese testi loodud teenust.
    [TestCaseOrderer("SeleniumTests.PriorityOrderer", "SeleniumTests")]
    public class ServiceTests
    {
        private static readonly string ThisRunGuid =
            Guid.NewGuid().ToString();

        public static string ThisRunServiceName { get; set; } =
            string.Empty;

        public string[] DataOfService1 { get; set; } = new[]
        {
            $"Volvo service {ThisRunGuid}",
            "100000",
            "Automobile",
            "clean volvo car"
        };

        private const string FrontendUrl = "http://localhost:5173/";

        [Fact]
        [Order(1)]
        public void Should_NavigateToCreate_AddService_WithCorrectData()
        {
            // Ülesseade
            IWebDriver driver = CreateBrowser();
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            driver.Navigate().GoToUrl(FrontendUrl);

            wait.Until(d => d.FindElement(By.Id("RL_Services"))).Click();
            wait.Until(d => d.FindElement(By.Id("createService"))).Click();

            // Tegevus
            InputServiceData(driver, wait, DataOfService1);
            ThisRunServiceName = DataOfService1[0];

            driver.FindElement(By.Id("saveService")).Click();

            // Kontroll
            var serviceButton = GetServiceButton(ThisRunServiceName);

            wait.Until(d => d.FindElements(serviceButton).Count > 0);
            driver.FindElement(serviceButton).Click();

            AssertServiceDetails(driver, wait, DataOfService1);

            // Brauser jäetakse avatuks, et testi tulemust saaks vaadata.
        }

        [Fact]
        [Order(2)]
        public void Should_NavigateToDetailsOfService_WithPreviouslyCorrectData()
        {
            // Ülesseade
            IWebDriver driver = CreateBrowser();
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            driver.Navigate().GoToUrl(FrontendUrl);

            // Tegevus
            wait.Until(d => d.FindElement(By.Id("RL_Services"))).Click();

            var serviceButton = GetServiceButton(ThisRunServiceName);

            wait.Until(d => d.FindElements(serviceButton).Count > 0);
            driver.FindElement(serviceButton).Click();

            // Kontroll
            AssertServiceDetails(driver, wait, DataOfService1);

            // Brauser jäetakse avatuks, et testi tulemust saaks vaadata.
        }

        private static IWebDriver CreateBrowser()
        {
            var driver = new FirefoxDriver();
            driver.Manage().Window.Maximize();
            return driver;
        }

        private static void InputServiceData(
            IWebDriver driver,
            WebDriverWait wait,
            string[] dataOfService)
        {
            wait.Until(d => d.FindElement(By.Id("serviceName")))
                .SendKeys(dataOfService[0]);

            driver.FindElement(By.Id("price"))
                .SendKeys(dataOfService[1]);

            driver.FindElement(By.Id("category"))
                .SendKeys(dataOfService[2]);

            driver.FindElement(By.Id("description"))
                .SendKeys(dataOfService[3]);
        }

        private static By GetServiceButton(string serviceName)
        {
            return By.XPath(
                $"//button[normalize-space()='{serviceName}']");
        }

        private static void AssertServiceDetails(
            IWebDriver driver,
            WebDriverWait wait,
            string[] dataOfService)
        {
            AssertDetail(
                driver,
                wait,
                By.Id("serviceDetailsName"),
                dataOfService[0]);

            AssertDetail(
                driver,
                wait,
                By.Id("serviceDetailsDescription"),
                dataOfService[3]);

            AssertDetail(
                driver,
                wait,
                By.Id("serviceDetailsPrice"),
                $"Price: {dataOfService[1]}");

            AssertDetail(
                driver,
                wait,
                By.Id("serviceDetailsCategory"),
                $"Category: {dataOfService[2]}");
        }

        private static void AssertDetail(
            IWebDriver driver,
            WebDriverWait wait,
            By locator,
            string expectedText)
        {
            wait.Until(d =>
                d.FindElements(locator).Count > 0 &&
                d.FindElement(locator).Text.Trim() == expectedText);

            Assert.Equal(
                expectedText,
                driver.FindElement(locator).Text.Trim());
        }
    }
}