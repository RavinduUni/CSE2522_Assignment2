using CSE2522_Assignment2.Pages;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSE2522_Assignment2.Tests
{
    [TestFixture]
    public class TextInputTests : BaseTest
    {
        [TestCase(TestName = "TC001_1 - Text Input - Verification of the page")]
        public void VerifyTextInputPage()
        {
            TextInputPage textInputPage = new TextInputPage(driver);
            textInputPage.NavigateToTextInputPage();


            Thread.Sleep(2000); 
            Assert.That(textInputPage.IsPageLoaded(), Is.True, "Text Input page did not load correctly.");
        }

        [TestCase(TestName = "TC001_2 - Text Input - Change button name functionality")]
        public void ChangeButtonNameFunctionality()
        {
            TextInputPage textInputPage = new TextInputPage(driver);
            textInputPage.NavigateToTextInputPage();
            Thread.Sleep(2000); 
            string newButtonName = "New Button Name";
            textInputPage.EnterText(newButtonName);
            textInputPage.ClickChangeNameButton();
            Thread.Sleep(2000); 
            Assert.That(textInputPage.GetButtonText(), Is.EqualTo(newButtonName), "Button name did not change correctly.");
        }

    }
}
