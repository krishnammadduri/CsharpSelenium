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
    public class ProductsPage
    {
        private IWebDriver driver;
        By checkout = By.PartialLinkText("Checkout");
        By cardTitle = By.CssSelector(".card-title");
        By addToCart = By.CssSelector(".card-footer button");


        public ProductsPage(IWebDriver driver)
        {
            this.driver = driver;
            PageFactory.InitElements(driver, this);
        }

        [FindsBy(How = How.TagName, Using = "app-card")]
        private IList<IWebElement> products;

        public IList<IWebElement> getProducts()
        {
            return products;

        }


        public void WaitForElementLoad()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(checkout));

        }

        public void selectProducts(String[] expectedProducts)
        {                   
                foreach (IWebElement product in products)
                {
                    string text = product.FindElement(cardTitle).Text;
                    TestContext.Progress.WriteLine(text);
                    if (expectedProducts.Contains(text))
                    {
                        product.FindElement(addToCart).Click();
                    }
                }
        }

        [FindsBy(How = How.CssSelector, Using = ".btn-primary")]
        private IWebElement checkoutHeader; 

        public IWebElement getCheckoutHeader()
        {
            return checkoutHeader;
        }

        public ShopPage clickCheckourHeader()
        {
            checkoutHeader.Click();
            return new ShopPage(driver);
        }
    }
}