using CSE2522_Assignment2.Pages;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSE2522_Assignment2.Tests
{
    [TestFixture]
    public class SampleAppTests : BaseTest
    {
        [TestCase(TestName = "TC002_1 - Sample App - Verification of the sample app page")]
        public void VerifySampleAppPage()
        {
            SampleAppPage sampleAppPage = new SampleAppPage(driver);
            sampleAppPage.NavigateToSampleAppPage();
            Thread.Sleep(2000);
            Assert.That(sampleAppPage.IsPageLoaded(), Is.True, "Sample App page did not load correctly.");
        }

        [TestCase(TestName = "TC002_2 - Sample App - Verification of a successful login")]
        public void VerifySuccessfullLogin()
        {
            SampleAppPage sampleAppPage = new SampleAppPage(driver);
            sampleAppPage.NavigateToSampleAppPage();
            Thread.Sleep(2000);
            sampleAppPage.Login("testuser", "pwd");
            Thread.Sleep(2000);
            Assert.That(sampleAppPage.GetLoginStatusMessage(), Is.EqualTo("Welcome, testuser!"), "Login was not successful.");
        }

        [TestCase(TestName = "TC002_3 - Sample App - Verification of an unsuccessful login")]
        public void VerifyUnsuccessfulLogin()
        {
            SampleAppPage sampleAppPage = new SampleAppPage(driver);
            sampleAppPage.NavigateToSampleAppPage();
            Thread.Sleep(2000);
            sampleAppPage.Login("testuser", "wrongpassword");
            Thread.Sleep(2000);
            Assert.That(sampleAppPage.GetLoginStatusMessage(), Is.EqualTo("Invalid username/password"), "Login was not unsuccessful.");
        }
    }
}
