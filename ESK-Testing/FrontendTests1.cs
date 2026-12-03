using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESK_Testing
{
    [TestCaseOrderer("ESK_Testing.PriorityOrderer", "ESK_Testing")]
    public class FrontendTests1
    {
        public static string ThisRunGuid { get; set; }
        public static string[] DataOfSkatepark1 { get; set; } = { Guid.NewGuid().ToString(), "SeleniumDescription", "tln", "pst", "12", "15" };
        public static string[] DataOfSkatepark2 { get; set; } = { "name", "city", "address", "15", "4", "cool" };

        [Fact]//test
        [Order(1)]//järjekorra number
        public void Should_NavigateToCreate_AddSkatepark_WithCorrectData()
        {
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(200);

            IWebElement navigateToSkateparks = driver.FindElement(By.Id("RL_Skateparks"));
            navigateToSkateparks.Click();
            Thread.Sleep(200);
            IWebElement navigateToCreateSkatepark = driver.FindElement(By.Id("CreateSkatepark"));
            navigateToCreateSkatepark.Click();

            InputSkateparkData(driver, DataOfSkatepark1);
            IWebElement saveButton = driver.FindElement(By.Id("saveSkatepark"));
            saveButton.Click();
            Thread.Sleep(250);

            IWebElement thisSkateparkButton = driver.FindElement(By.XPath($"//button[text()='{DataOfSkatepark1[0]}']"));
            thisSkateparkButton.Click();

            string skateparkNameDetail = driver.FindElement(By.Id("skateparkNameDetail")).Text;
            string skateparkDescriptionDetail = driver.FindElement(By.Id("skateparkDescriptionDetail")).Text;
            string skateparkCityDetail = driver.FindElement(By.Id("skateparkCityDetail")).Text;
            string skateparkAddressDetail = driver.FindElement(By.Id("skateparkAddressDetail")).Text;

            driver.Quit();

            Assert.Equal(DataOfSkatepark1[0], skateparkNameDetail);
            Assert.Equal(DataOfSkatepark1[1], skateparkDescriptionDetail);
            Assert.Equal(DataOfSkatepark1[2], skateparkCityDetail);
            Assert.Equal(DataOfSkatepark1[3], skateparkAddressDetail);
        }
        [Fact]
        [Order(2)]
        public void Should_NavigateToDetailsOfSkatepark_WithPreviouslyCorrectData()
        {
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(200);

            IWebElement navigateToSkateparks = driver.FindElement(By.Id("RL_Skateparks"));
            navigateToSkateparks.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisSkatepark = driver.FindElement(By.XPath($"//button[text()='{DataOfSkatepark1[0]}']"));
            thisSkatepark.Click();
            //kontroll
            string skateparkNameDetail = driver.FindElement(By.Id("skateparkNameDetail")).Text;
            string skateparkDescriptionDetail = driver.FindElement(By.Id("skateparkDescriptionDetail")).Text;

            driver.Quit();

            Assert.Equal(DataOfSkatepark1[0], skateparkNameDetail);
            Assert.Equal(DataOfSkatepark1[1], skateparkDescriptionDetail);
        }

        [Fact]
        [Order(3)]
        public void Should_UpdatePreviouslyCreatedSkatepark_WithNewCorrectData()
        {
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(200);

            IWebElement navigateToSkateparks = driver.FindElement(By.Id("RL_Skateparks"));
            navigateToSkateparks.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisSkatepark = driver.FindElement(By.XPath($"//button[text()='{DataOfSkatepark1[0]}']"));
            thisSkatepark.Click();
            //kontroll
            string skateparkNameDetail = driver.FindElement(By.Id("skateparkNameDetail")).Text;
            string skateparkDescriptionDetail = driver.FindElement(By.Id("skateparkDescriptionDetail")).Text;

            driver.Quit();

            Assert.Equal(DataOfSkatepark1[0], skateparkNameDetail);
            Assert.Equal(DataOfSkatepark1[1], skateparkDescriptionDetail);
        }

        private static void InputSkateparkData(IWebDriver driver, string[] dataOfSkatepark)
        {
            IWebElement inputName = driver.FindElement(By.Id("name"));
            inputName.Clear();
            inputName.Click();
            inputName.SendKeys(dataOfSkatepark[0]);

            IWebElement inputDescription = driver.FindElement(By.Id("description"));
            inputDescription.Clear();
            inputDescription.Click();
            inputDescription.SendKeys(dataOfSkatepark[1]);

            IWebElement inputCity = driver.FindElement(By.Id("city"));
            inputCity.Clear();
            inputCity.Click();
            inputCity.SendKeys(dataOfSkatepark[2]);

            IWebElement inputAddress = driver.FindElement(By.Id("address"));
            inputAddress.Clear();
            inputAddress.Click();
            inputAddress.SendKeys(dataOfSkatepark[3]);

            IWebElement inputLatitude = driver.FindElement(By.Id("latitude"));
            inputLatitude.Clear();
            inputLatitude.Click();
            inputLatitude.SendKeys(dataOfSkatepark[4]);

            IWebElement inputLongitude = driver.FindElement(By.Id("longitude"));
            inputLongitude.Clear();
            inputLongitude.Click();
            inputLongitude.SendKeys(dataOfSkatepark[5]);

        }
    }
}