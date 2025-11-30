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
    public class ShopPage :Base
    {
        private IWebDriver driver;
        By item = By.PartialLinkText("iphone");
        public ShopPage(IWebDriver driver)        
        {
        this.driver = driver;
            PageFactory.InitElements(driver, this);
        }

        public void WaitForProductsToLoad()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(item));

        }

        [FindsBy(How = How.CssSelector, Using = "h4 a")]
        private IList<IWebElement> shopItems;

        public IList<IWebElement> getShopItems()
        {
            return shopItems;
        }

        public PurchasePage clickCheckout(string[] actualProducts)
        {
           for (int i = 0; i < shopItems.Count; i++)
            {

                actualProducts[i] = shopItems[i].Text;
                TestContext.Progress.WriteLine(actualProducts[i]);
            }

            return new PurchasePage(driver);
        }

        [FindsBy(How = How.CssSelector, Using = ".btn-success")]
        private IWebElement checkoutbutton;

        public void clickCheckoutButton()
        {
            checkoutbutton.Click();
        }



    }
}
