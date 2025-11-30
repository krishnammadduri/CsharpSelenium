using CSharpSeleniumFramework.utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpSeleniumFramework.pageObjects
{
    public class PurchasePage : Base
    {
        private IWebDriver driver;
        By visibleCountry = By.LinkText("India");
     public PurchasePage(IWebDriver driver) 
        {
        this.driver = driver;
            PageFactory.InitElements(driver, this);
        }

        [FindsBy(How = How.Id, Using = "country")]
        private IWebElement coutry;

        public IWebElement getCountry()
        {
            return coutry;
        }

     public void WaitForCountry()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(visibleCountry));

        }

        [FindsBy(How = How.LinkText, Using = "India")]
        private IWebElement selectedCountry;

        [FindsBy(How = How.CssSelector, Using = ".checkbox")]
        private IWebElement checkbox;

        [FindsBy(How = How.CssSelector, Using = ".btn-success")]
        private IWebElement purchasebutton;

        [FindsBy(How = How.CssSelector, Using = ".alert-success")]
        private IWebElement alertMessage;

        public String purchaseProducts()
        {
            
            coutry.SendKeys("ind");
            WaitForCountry();
            selectedCountry.Click();
            checkbox.Click();
            purchasebutton.Click();
            string confirmtext = alertMessage.Text;
            TestContext.Progress.WriteLine(confirmtext);
            return confirmtext;
            
        }
        

    }
}
