using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESK_Testing
{
    [TestCaseOrderer("ESK_Testing.PriorityOrderer", "ESK_Testing")]
    public class FrontendTests1
    {
        [Fact]//test
        [Order(1)]//järjekorra number
        public void Should_NavigateToCreate_AddSkatepark_WithCorrectData()
        {
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "https://localhost:5173";

            IWebElement navigateToSkateparks = driver.FindElement(By.Id("RL_Skateparks"));
            navigateToSkateparks.Click();
            Thread.Sleep(200);
            IWebElement navigateToCreateSkatepark = driver.FindElement(By.Id("CreateSkatepark"));
            navigateToCreateSkatepark.Click();

            CreateSkatepark(driver);
            IWebElement saveButton = driver.FindElement(By.Id("saveSkatepark"));
            Thread.Sleep(250);

            IWebElement thisSkateparkButton = driver.FindElement(By.XPath("//button[text()='SeleniumName']"));
            thisSkateparkButton.Click();

        }

        private static void CreateSkatepark(IWebDriver driver)
        {
            IWebElement inputName = driver.FindElement(By.Id("name"));
            inputName.SendKeys("SeleniumName");

            IWebElement inputCity = driver.FindElement(By.Id("city"));
            inputCity.SendKeys("SeleniumCity");

            IWebElement inputaddress = driver.FindElement(By.Id("address"));
            inputaddress.SendKeys("SeleniumAddress");

            IWebElement inputlatitude = driver.FindElement(By.Id("latitude"));
            inputlatitude.SendKeys("SeleniumLatitude");

            IWebElement inputlongitude = driver.FindElement(By.Id("longitude"));
            inputlongitude.SendKeys("SeleniumLongitude");

            IWebElement inputdescription = driver.FindElement(By.Id("description"));
            inputdescription.SendKeys("SeleniumDescription");
        }
    }
}