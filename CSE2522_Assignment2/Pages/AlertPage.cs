using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSE2522_Assignment2.Pages
{
    public class AlertPage
    {
        private IWebDriver driver;

        public AlertPage(IWebDriver webDriver)
        {
            driver = webDriver;
        }

        private By alertsLink = By.LinkText("Alerts");
        private By alertButton = By.Id("alertButton");
        private By confirmButton = By.Id("confirmButton");
        private By promptButton = By.Id("promptButton");

        public void NavigateToAlerts()
        {
            driver.FindElement(alertsLink).Click();
        }

        public bool IsPageLoaded()
        {
            return driver.FindElement(alertButton).Displayed &&
                driver.FindElement(confirmButton).Displayed &&
                driver.FindElement(promptButton).Displayed;
        }

        public void ClickAlertButton()
        {
            driver.FindElement(alertButton).Click();
        }

        public void ClickConfirmButton()
        {
            driver.FindElement(confirmButton).Click();
        }

        public void ClickPromptButton()
        {
            driver.FindElement(promptButton).Click();
        }

        public string GetAlertTextAndAccept()
        {
            IAlert alert = driver.SwitchTo().Alert();
            string? text = alert.Text;
            alert.Accept();
            return text ?? string.Empty;
        }

        public string GetAlertTextAndDismiss()
        {
            IAlert alert = driver.SwitchTo().Alert();
            string? text = alert.Text;
            alert.Dismiss();
            return text ?? string.Empty;
        }

        public string SendKeysToAlertAcceptAndGetResultAlert(string text)
        {
            IAlert alert = driver.SwitchTo().Alert();
            alert.SendKeys(text);
            alert.Accept();
            
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(drv => {
                try
                {
                    drv.SwitchTo().Alert();
                    return true;
                }
                catch (NoAlertPresentException)
                {
                    return false;
                }
            });
            
            IAlert resultAlert = driver.SwitchTo().Alert();
            string? resultText = resultAlert.Text;
            resultAlert.Accept();
            return resultText ?? string.Empty;
        }

        public string DismissAlertAndGetResultAlert()
        {
            IAlert alert = driver.SwitchTo().Alert();
            alert.Dismiss();
            
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(drv => {
                try
                {
                    drv.SwitchTo().Alert();
                    return true;
                }
                catch (NoAlertPresentException)
                {
                    return false;
                }
            });
            
            IAlert resultAlert = driver.SwitchTo().Alert();
            string? resultText = resultAlert.Text;
            resultAlert.Accept();
            return resultText ?? string.Empty;
        }
    }
}
