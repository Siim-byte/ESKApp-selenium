using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;

namespace ESK_Testing
{
    [TestCaseOrderer("ESK_Testing.PriorityOrderer", "ESK-Testing")]
    [assembly: CollectionBehavior(DisableTestParallelization = true)]
    public class UserTests
    {
        public static string ThisRunGuid { get; set; }
        public string[] DataOfUser1 { get; set; } = { Guid.NewGuid().ToString(), "test@test.com", "Martins!" };
        public string[] DataOfUser2 { get; set; } = { Guid.NewGuid().ToString(), "test@test.com", "Martins!" };

        private const string RegisterUrl = "http://localhost:5173/register";
        private const string LoginUrl = "http://localhost:5173/login";

        [Fact] //siin on test
        [Order(1)] //järjekorranumber

        //test 1 create: registeerib kasutaja ja kontrollib kas kasutaja suunadakse /login lehele 
        public void Should_Register_AddUser_WithCorrectData()
        {
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = RegisterUrl;
            Thread.Sleep(500);

            //tegevus
            InputUserData(driver, DataOfUser1);
            ThisRunGuid = DataOfUser1[0];

            IWebElement registerButton = driver.FindElement(By.XPath("//button[text()='Register']"));
            registerButton.Click();
            Thread.Sleep(1500);

            //kontroll
            string currentUrl = driver.Url;

            driver.Quit();

            Assert.Equal(LoginUrl, currentUrl);
        }

        private static void InputUserData(IWebDriver driver, string[] dataOfUser)
        {
            IWebElement inputName = driver.FindElement(By.Id("Display_name"));
            inputName.Clear();
            inputName.Click();
            inputName.SendKeys(dataOfUser[0]);

            IWebElement inputEmail = driver.FindElement(By.Id("Email"));
            inputEmail.Clear();
            inputEmail.Click();
            inputEmail.SendKeys(dataOfUser[1]);

            IWebElement inputPassword = driver.FindElement(By.Id("Password"));
            inputPassword.Clear();
            inputPassword.Click();
            inputPassword.SendKeys(dataOfUser[2]);

            IWebElement inputPasswordConfirm = driver.FindElement(By.Id("PasswordConfirmation"));
            inputPasswordConfirm.Clear();
            inputPasswordConfirm.Click();
            inputPasswordConfirm.SendKeys(dataOfUser[2]);
        }
    }
}
