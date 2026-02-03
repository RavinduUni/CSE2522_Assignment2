using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSE2522_Assignment2.Pages
{
    public class ClientSideDelayPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public ClientSideDelayPage(IWebDriver webDriver)
        {
            driver = webDriver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        private By clientDelayLink = By.LinkText("Client Side Delay");
        private By triggerButton = By.Id("ajaxButton");
        private By loadingIndicator = By.Id("spinner");
        private By resultText = By.ClassName("bg-success");

        public void NavigateToClientSideDelayPage()
        {
            driver.FindElement(clientDelayLink).Click();
        }

        public bool IsPageLoaded()
        {
            return driver.FindElement(triggerButton).Displayed;
        }

        public void ClickTriggerButton()
        {
            driver.FindElement(triggerButton).Click();
        }

        public void WaitForLoadingIndicator()
        {
            wait.Until(driver => driver.FindElement(loadingIndicator).Displayed);
            wait.Until(driver => !driver.FindElement(loadingIndicator).Displayed);
        }

        public void WaitForResultText()
        {
            wait.Until(driver => driver.FindElement(resultText).Displayed);
        }

        public string GetResultText()
        {
            return driver.FindElement(resultText).Text;
        }
    }
}
