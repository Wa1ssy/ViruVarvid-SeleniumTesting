using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace SeleniumTests
{
    public class ServiceTests
    {
        private const string FrontendUrl = "http://localhost:5173/";

        [Fact]
        public void Should_NavigateToCreate_AddService_WithCorrectData()
        {
            // Ülesseade
            IWebDriver driver = CreateBrowser();
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            driver.Navigate().GoToUrl(FrontendUrl);

            var serviceData = CreateServiceData();

            // Tegevus
            CreateService(driver, wait, serviceData);

            // Kontroll
            var serviceButton = GetServiceButton(serviceData[0]);
            wait.Until(d => d.FindElements(serviceButton).Count > 0);

            Assert.Equal(
                serviceData[0],
                driver.FindElement(serviceButton).Text.Trim());

            // Brauser jäetakse avatuks.
        }

        [Fact]
        public void Should_NavigateToDetailsOfService_WithCorrectData()
        {
            // Ülesseade
            IWebDriver driver = CreateBrowser();
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            driver.Navigate().GoToUrl(FrontendUrl);

            var serviceData = CreateServiceData();

            // Tegevus
            CreateService(driver, wait, serviceData);

            var serviceButton = GetServiceButton(serviceData[0]);
            wait.Until(d => d.FindElements(serviceButton).Count > 0);
            driver.FindElement(serviceButton).Click();

            // Kontroll
            AssertServiceDetails(driver, wait, serviceData);

            // Brauser jäetakse avatuks.
        }

        [Fact]
        public void Should_UpdateCreatedService_WithNewCorrectData()
        {
            // Ülesseade
            IWebDriver driver = CreateBrowser();
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            driver.Navigate().GoToUrl(FrontendUrl);

            var originalData = CreateServiceData();
            var updatedData = CreateServiceData(
                "edited Volvo service",
                "222222",
                "Automobile",
                "edited volvo car");

            // Tegevus
            CreateService(driver, wait, originalData);

            var serviceButton = GetServiceButton(originalData[0]);
            wait.Until(d => d.FindElements(serviceButton).Count > 0);
            driver.FindElement(serviceButton).Click();

            wait.Until(d => d.FindElement(By.Id("editService"))).Click();

            // Ootame, kuni olemasoleva teenuse andmed on muutmisvormi laetud.
            wait.Until(d =>
                d.FindElement(By.Id("serviceName"))
                    .GetAttribute("value") == originalData[0]);

            InputServiceData(driver, wait, updatedData);
            driver.FindElement(By.Id("saveService")).Click();

            // Kontroll
            AssertServiceDetails(driver, wait, updatedData);

            // Brauser jäetakse avatuks.
        }

        private static IWebDriver CreateBrowser()
        {
            var driver = new FirefoxDriver();
            driver.Manage().Window.Maximize();
            return driver;
        }

        private static string[] CreateServiceData(
            string namePrefix = "Volvo service",
            string price = "100000",
            string category = "Automobile",
            string description = "clean volvo car")
        {
            return new[]
            {
                $"{namePrefix} {Guid.NewGuid():N}",
                price,
                category,
                description
            };
        }

        private static void CreateService(
            IWebDriver driver,
            WebDriverWait wait,
            string[] serviceData)
        {
            wait.Until(d => d.FindElement(By.Id("RL_Services"))).Click();
            wait.Until(d => d.FindElement(By.Id("createService"))).Click();

            InputServiceData(driver, wait, serviceData);

            driver.FindElement(By.Id("saveService")).Click();

            var serviceButton = GetServiceButton(serviceData[0]);
            wait.Until(d => d.FindElements(serviceButton).Count > 0);
        }

        private static void InputServiceData(
            IWebDriver driver,
            WebDriverWait wait,
            string[] serviceData)
        {
            var serviceName = wait.Until(
                d => d.FindElement(By.Id("serviceName")));
            serviceName.Clear();
            serviceName.SendKeys(serviceData[0]);

            var price = driver.FindElement(By.Id("price"));
            price.Clear();
            price.SendKeys(serviceData[1]);

            var category = driver.FindElement(By.Id("category"));
            category.Clear();
            category.SendKeys(serviceData[2]);

            var description = driver.FindElement(By.Id("description"));
            description.Clear();
            description.SendKeys(serviceData[3]);
        }

        private static By GetServiceButton(string serviceName)
        {
            return By.XPath(
                $"//button[normalize-space()='{serviceName}']");
        }

        private static void AssertServiceDetails(
            IWebDriver driver,
            WebDriverWait wait,
            string[] serviceData)
        {
            AssertDetail(
                driver,
                wait,
                By.Id("serviceDetailsName"),
                serviceData[0]);

            AssertDetail(
                driver,
                wait,
                By.Id("serviceDetailsDescription"),
                serviceData[3]);

            AssertDetail(
                driver,
                wait,
                By.Id("serviceDetailsPrice"),
                $"Price: {serviceData[1]}");

            AssertDetail(
                driver,
                wait,
                By.Id("serviceDetailsCategory"),
                $"Category: {serviceData[2]}");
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