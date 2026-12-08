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
        public string[] DataOfUser2 { get; set; } = { Guid.NewGuid().ToString(), "martins@test.com", "Test!" };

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
        [Fact]
        [Order(2)]
        // test 2 read: logib sisse test 1 andmetega ja kontrollib kas kasutaja suunatakse /profile lehele ning kas seal on õige nimi ja email
        public void Should_NavigateToDetailsOfUser_WithPreviouslyCorrectData()
        {
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            LoginAsUser(driver, ThisRunGuid, DataOfUser1[2]);

            //tegevus
            IWebElement navigateToProfile = driver.FindElement(By.Id("RL_Profile"));
            navigateToProfile.Click();
            Thread.Sleep(1000);

            //kontroll
            string profileNameDetail = driver.FindElement(By.Id("profileNameDetail")).Text;
            string profileEmailDetail = driver.FindElement(By.Id("profileEmailDetail")).Text;

            driver.Quit();

            Assert.Equal(ThisRunGuid, profileNameDetail);
            Assert.Equal(DataOfUser1[1], profileEmailDetail);
        }
        [Fact]
        [Order(3)]
        // test 3 update: logib sisse test 1 andmetega, muudab andmed nagu email ja nimi, salvestab andmed ja kontrollib kas kasutaja suunatakse /profile lehele õigete andmetega
        public void Should_UpdatePreviouslyCreatedUser_WithNewCorrectData()
        {
            IWebDriver driver = new FirefoxDriver();
            LoginAsUser(driver, ThisRunGuid, DataOfUser1[2]);

            IWebElement navigateToProfile = driver.FindElement(By.Id("RL_Profile"));
            navigateToProfile.Click();
            Thread.Sleep(500);

            IWebElement editButton = driver.FindElement(By.XPath("//button[text()='Edit']"));
            editButton.Click();
            Thread.Sleep(200);

            ClearUserData(driver);
            Thread.Sleep(100);
            InputUpdatedUserData(driver, DataOfUser2);
            Thread.Sleep(200);

            IWebElement saveProfileButton = driver.FindElement(By.XPath("//button[text()='Save Profile']"));
            saveProfileButton.Click();
            ThisRunGuid = DataOfUser2[0];
            Thread.Sleep(1500);

            string profileNameDetail = driver.FindElement(By.Id("profileNameDetail")).Text;
            string profileEmailDetail = driver.FindElement(By.Id("profileEmailDetail")).Text;

            driver.Quit();

            Assert.Equal(ThisRunGuid, profileNameDetail);
            Assert.Equal(DataOfUser2[1], profileEmailDetail);
        }
        [Fact]
        [Order(4)]
        // test 4 delete: logib sisse uuendatud andmetega (test 3) ja kontrollib profiili andmeid, kustutab konto ja kontrollib kas kasutaja suunatakse /login lehele
        public void Should_DeletePreviouslyCreatedUser_WhenUserFound()
        {
            bool canAssert = false;
            IWebDriver driver = new FirefoxDriver();
            LoginAsUser(driver, ThisRunGuid, DataOfUser1[2]);

            IWebElement navigateToProfile = driver.FindElement(By.Id("RL_Profile"));
            navigateToProfile.Click();
            Thread.Sleep(1000);

            string profileNameDetail = driver.FindElement(By.Id("profileNameDetail")).Text;
            string profileEmailDetail = driver.FindElement(By.Id("profileEmailDetail")).Text;

            bool isDeleted = false;
            if (profileNameDetail == ThisRunGuid && profileEmailDetail == DataOfUser2[1])
            {
                canAssert = true;

                IWebElement deleteAccountButton = driver.FindElement(By.XPath("//button[text()='Delete Account']"));
                deleteAccountButton.Click();

                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(2));
                IAlert alert = wait.Until(d => d.SwitchTo().Alert());
                Thread.Sleep(2000);
                alert.Accept();
                Thread.Sleep(1000);

                isDeleted = driver.Url.Contains("/login");
            }

            Assert.True(canAssert);
            Assert.True(isDeleted);
            driver.Quit();
        }
        private static void ClearUserData(IWebDriver driver)
        {
            IWebElement inputName = driver.FindElement(By.Id("Display_name"));
            inputName.Clear();

            IWebElement inputEmail = driver.FindElement(By.Id("Email"));
            inputEmail.Clear();
            Thread.Sleep(100);
        }
        private static void InputUpdatedUserData(IWebDriver driver, string[] dataOfUser)
        {
            IWebElement inputName = driver.FindElement(By.Id("Display_name"));
            inputName.Clear();
            inputName.Click();
            inputName.SendKeys(dataOfUser[0]);

            IWebElement inputEmail = driver.FindElement(By.Id("Email"));
            inputEmail.Clear();
            inputEmail.Click();
            inputEmail.SendKeys(dataOfUser[1]);
        }
        private static void LoginAsUser(IWebDriver driver, string username, string password)
        {
            driver.Url = LoginUrl;
            Thread.Sleep(500);

            IWebElement userNameInput = driver.FindElement(By.Id("UserName"));
            userNameInput.Clear();
            userNameInput.SendKeys(username);

            IWebElement passwordInput = driver.FindElement(By.Id("Password"));
            passwordInput.Clear();
            passwordInput.SendKeys(password);

            IWebElement loginButton = driver.FindElement(By.XPath("//button[text()='Log in']"));
            loginButton.Click();

            Thread.Sleep(1500);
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
