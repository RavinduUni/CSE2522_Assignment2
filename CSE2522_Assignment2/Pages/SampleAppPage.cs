using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSE2522_Assignment2.Pages
{
    public class SampleAppPage
    {
        private IWebDriver driver;

        public SampleAppPage(IWebDriver webDriver)
        {
            driver = webDriver;
        }

        private By sampleApplink = By.LinkText("Sample App");
        private By userNameField = By.Name("UserName");
        private By passwordField = By.Name("Password");
        private By loginButton = By.Id("login");

        public void NavigateToSampleAppPage()
        {
            driver.FindElement(sampleApplink).Click();
        }

        public bool IsPageLoaded()
        {
            return driver.FindElement(userNameField).Displayed && 
                   driver.FindElement(passwordField).Displayed && 
                   driver.FindElement(loginButton).Displayed;
        }

        public void Login(string username, string password)
        {
            driver.FindElement(userNameField).Clear();
            driver.FindElement(userNameField).SendKeys(username);

            driver.FindElement(passwordField).Clear();
            driver.FindElement(passwordField).SendKeys(password);

            driver.FindElement(loginButton).Click();
        }

        public string GetLoginStatusMessage()
        {
            return driver.FindElement(By.Id("loginstatus")).Text;
        }
    }
}
