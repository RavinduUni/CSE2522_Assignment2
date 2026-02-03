using CSE2522_Assignment2.Pages;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSE2522_Assignment2.Tests
{
    [TestFixture]
    public class AlertTests : BaseTest
    {
        [TestCase(TestName = "TC004_1 - Alerts - Verification of the Alerts page")]
        public void VerifyAlertsPage()
        {
            AlertPage page = new AlertPage(driver);
            page.NavigateToAlerts();

            Thread.Sleep(2000); 
            Assert.That(page.IsPageLoaded(), "Alerts page did not load correctly.");
        }

        [TestCase(TestName = "TC004_2 - Alerts - Verification of alert text")]
        public void VerifyAlertText()
        {
            AlertPage page = new AlertPage(driver);
            page.NavigateToAlerts();
            Thread.Sleep(2000);

            page.ClickAlertButton();
            Thread.Sleep(2000);
            string alertText = page.GetAlertTextAndDismiss();
            Assert.That(alertText, Does.Contain("Today is a working day").Or.Contain("less likely a holiday"),
                "The alert text did not match the expected CSV value.");
        }

        [TestCase(TestName = "TC004_3 - Alerts - Verification of the Alert text depneding on the first alert")]
        public void VerifyConfirmAlertAccept()
        {
            AlertPage page = new AlertPage(driver);
            page.NavigateToAlerts();
            Thread.Sleep(2000);

            page.ClickConfirmButton();
            Thread.Sleep(2000);

            string confirmFirstAlertText = page.GetAlertTextAndAccept();
            Assert.That(
                confirmFirstAlertText.Contains("Today is Friday"),
                "The first confirmation alert text was incorrect."
            );

            Thread.Sleep(2000);
            string confirmSecondAlertText = page.GetAlertTextAndAccept();
            Assert.That(
                confirmSecondAlertText.Contains("Yes"),
                "The second confirmation alert text was incorrect."
            );

            Thread.Sleep(2000);
            page.ClickConfirmButton();
            Thread.Sleep(2000);

            string CancelFirstAlertText = page.GetAlertTextAndDismiss();
            Assert.That(
                CancelFirstAlertText.Contains("Today is Friday"),
                "The first confirmation alert text was incorrect."
            );

            Thread.Sleep(2000);
            string CancelSecondAlertText = page.GetAlertTextAndDismiss();
            Assert.That(
                CancelSecondAlertText.Contains("No"),
                "The second confirmation alert text was incorrect."
            );

        }

        [TestCase("dogs", TestName = "TC004_4 - Alerts - Verification of the Alert prompt")]
        public void VerifyPromptAlert(string inputText)
        {
            AlertPage page = new AlertPage(driver);

            page.NavigateToAlerts();
            Thread.Sleep(2000);

            page.ClickPromptButton();
            Thread.Sleep(2000);

            string promptAlertText = page.SendKeysToAlertAcceptAndGetResultAlert(inputText);
            Thread.Sleep(2000);
            Assert.That(
                promptAlertText.Contains(inputText),
                "The prompt alert text did not contain the input text."
            );

            page.ClickPromptButton();
            Thread.Sleep(2000);

            string promptAlertNoInputText = page.DismissAlertAndGetResultAlert();
            Thread.Sleep(2000);
            Assert.That(
                promptAlertNoInputText.Contains("User value: no answer"),
                "The prompt alert text did not indicate null for no input."
            );

        }
    }
}
