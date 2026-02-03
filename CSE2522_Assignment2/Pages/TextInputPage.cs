using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSE2522_Assignment2.Pages
{
    public class TextInputPage
    {
        private IWebDriver driver;

        public TextInputPage(IWebDriver webDriver)
        {
            driver = webDriver;
        }

        private By txtInputLink = By.LinkText("Text Input");
        private By txtInputField = By.Id("newButtonName");
        private By btnChangeName = By.Id("updatingButton");

        public void NavigateToTextInputPage()
        {
            driver.FindElement(txtInputLink).Click();
        }

        public bool IsPageLoaded()
        {
            return driver.FindElement(txtInputField).Displayed && driver.FindElement(btnChangeName).Displayed;
        }

        public void EnterText(string text)
        {
            driver.FindElement(txtInputField).Clear();
            driver.FindElement(txtInputField).SendKeys(text);
        }

        public void ClickChangeNameButton()
        {
            driver.FindElement(btnChangeName).Click();
        }

        public string GetButtonText()
        {
            return driver.FindElement(btnChangeName).Text;
        }
    }
}
