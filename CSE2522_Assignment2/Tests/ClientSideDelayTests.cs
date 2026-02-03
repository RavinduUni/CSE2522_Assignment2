using CSE2522_Assignment2.Pages;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSE2522_Assignment2.Tests
{
    [TestFixture]
    public class ClientSideDelayTests : BaseTest
    {
        [TestCase(TestName = "TC003_1 - Client Side Delay - Verificaiton of the page")]
        public void VerifyClientSideDelay()
        {
            ClientSideDelayPage page = new ClientSideDelayPage(driver);
            page.NavigateToClientSideDelayPage(); 

            Assert.That(page.IsPageLoaded(), Is.True, "Client Side Delay page did not load correctly.");

            page.ClickTriggerButton();

            Thread.Sleep(2000);

            page.WaitForLoadingIndicator();

            page.WaitForResultText();

            string result = page.GetResultText();
            Assert.That(result, Is.EqualTo("Data calculated on the client side."), "The result text is incorrect.");
        }
    }
}
