using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESK_Testing
{
    [TestCaseOrderer("ESK_Testing.PriorityOrderer", "ESK-Testing")]
    [assembly: CollectionBehavior(DisableTestParallelization = true)]
    public class FrontendTests1
    {
        public static string ThisRunGuid { get; set; }
        public static string[] DataOfSkatepark1 { get; set; } = { Guid.NewGuid().ToString(), "SeleniumDescription", "tln", "pst", "12", "15" };
        public static string[] DataOfSkatepark2 { get; set; } = { Guid.NewGuid().ToString(), "NewDescription", "trt", "mnt", "15", "4" };

        private const string LoginUrl = "http://localhost:5173/login";
        private const string AdminUsername = "Test";
        private const string AdminPassword = "Test";

        [Fact]
        [Order(1)]
        public void Should_NavigateToCreate_AddSkatepark_WithCorrectData()
        {
            IWebDriver driver = new FirefoxDriver();
            LoginAsAdmin(driver);

            IWebElement navigateToCreateSkatepark = driver.FindElement(By.Id("CreateSkatepark"));
            navigateToCreateSkatepark.Click();
            Thread.Sleep(200);

            InputSkateparkData(driver, DataOfSkatepark1);
            ThisRunGuid = DataOfSkatepark1[0];

            IWebElement saveButton = driver.FindElement(By.Id("saveSkatepark"));
            saveButton.Click();
            Thread.Sleep(500);

            IWebElement thisSkateparkButton = driver.FindElement(By.XPath($"//button[text()='{DataOfSkatepark1[0]}']"));
            thisSkateparkButton.Click();
            Thread.Sleep(500);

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
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(1000);

            IWebElement navigateToSkateparks = driver.FindElement(By.Id("RL_Skateparks"));
            navigateToSkateparks.Click();
            Thread.Sleep(500);

            IWebElement thisSkatepark = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisSkatepark.Click();
            Thread.Sleep(1000);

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
            FirefoxOptions privateOptions = new FirefoxOptions();
            privateOptions.AddArgument("--private");
            privateOptions.SetPreference("browser.privatebrowsing.autostart", true);

            IWebDriver driver = new FirefoxDriver(privateOptions);
            LoginAsAdmin(driver);

            IWebElement thisSkatepark = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisSkatepark.Click();
            Thread.Sleep(500);

            IWebElement thisEdit = driver.FindElement(By.Id("EditSkatepark"));
            thisEdit.Click();
            Thread.Sleep(200);

            ClearSkateparkData(driver);
            Thread.Sleep(100);
            InputSkateparkData(driver, DataOfSkatepark2);
            Thread.Sleep(200);

            IWebElement thisSave = driver.FindElement(By.Id("saveSkatepark"));
            thisSave.Click();
            ThisRunGuid = DataOfSkatepark2[0];
            Thread.Sleep(500);

            string skateparkNameDetail = driver.FindElement(By.Id("skateparkNameDetail")).Text;
            string skateparkDescriptionDetail = driver.FindElement(By.Id("skateparkDescriptionDetail")).Text;
            string skateparkCityDetail = driver.FindElement(By.Id("skateparkCityDetail")).Text;
            string skateparkAddressDetail = driver.FindElement(By.Id("skateparkAddressDetail")).Text;

            driver.Quit();

            Assert.Equal(ThisRunGuid, skateparkNameDetail);
            Assert.Equal(DataOfSkatepark2[1], skateparkDescriptionDetail);
            Assert.Equal(DataOfSkatepark2[2], skateparkCityDetail);
            Assert.Equal(DataOfSkatepark2[3], skateparkAddressDetail);
        }

        [Fact]
        [Order(4)]
        public void Should_DeletePreviouslyCreatedSkatepark_WhenSkateparkFound()
        {
            bool canAssert = false;
            IWebDriver driver = new FirefoxDriver();
            LoginAsAdmin(driver);

            IWebElement thisSkatepark = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisSkatepark.Click();
            Thread.Sleep(1000);

            string skateparkNameDetail = driver.FindElement(By.Id("skateparkNameDetail")).Text;
            string skateparkDescriptionDetail = driver.FindElement(By.Id("skateparkDescriptionDetail")).Text;
            string skateparkCityDetail = driver.FindElement(By.Id("skateparkCityDetail")).Text;
            string skateparkAddressDetail = driver.FindElement(By.Id("skateparkAddressDetail")).Text;

            bool isFound = false;
            if (skateparkNameDetail == ThisRunGuid &&
                skateparkDescriptionDetail == DataOfSkatepark2[1] &&
                skateparkCityDetail == DataOfSkatepark2[2] &&
                skateparkAddressDetail == DataOfSkatepark2[3])
            {
                canAssert = true;

                IWebElement deleteThis = driver.FindElement(By.Id("DeleteSkatepark"));
                deleteThis.Click();

                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(1));
                IAlert alert = wait.Until(d => d.SwitchTo().Alert());
                Thread.Sleep(2000);
                alert.Accept();
                Thread.Sleep(1000);

                var elements = driver.FindElements(By.TagName("button"));
                foreach (IWebElement driverItem in elements)
                {
                    if (driverItem.Text == ThisRunGuid)
                    {
                        isFound = true;
                        break;
                    }
                }
            }

            Assert.True(canAssert);
            Assert.False(isFound);
            driver.Quit();
        }

        private static void LoginAsAdmin(IWebDriver driver)
        {
            driver.Url = LoginUrl;
            Thread.Sleep(500);

            IWebElement userNameInput = driver.FindElement(By.Id("UserName"));
            userNameInput.Clear();
            userNameInput.SendKeys(AdminUsername);

            IWebElement passwordInput = driver.FindElement(By.Id("Password"));
            passwordInput.Clear();
            passwordInput.SendKeys(AdminPassword);

            IWebElement loginButton = driver.FindElement(By.XPath("//button[text()='Log in']"));
            loginButton.Click();

            Thread.Sleep(1500);
        }

        private void ClearSkateparkData(IWebDriver driver)
        {
            IWebElement inputName = driver.FindElement(By.Id("name"));
            inputName.Clear();

            IWebElement inputDescription = driver.FindElement(By.Id("description"));
            inputDescription.Clear();

            IWebElement inputCity = driver.FindElement(By.Id("city"));
            inputCity.Clear();

            IWebElement inputAddress = driver.FindElement(By.Id("address"));
            inputAddress.Clear();

            IWebElement inputLatitude = driver.FindElement(By.Id("latitude"));
            inputLatitude.Clear();

            IWebElement inputLongitude = driver.FindElement(By.Id("longitude"));
            inputLongitude.Clear();
            Thread.Sleep(100);

            inputDescription.SendKeys(Keys.Control + "a");
            inputDescription.SendKeys(Keys.Backspace);
            Thread.Sleep(100);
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