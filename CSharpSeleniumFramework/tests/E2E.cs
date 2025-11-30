using CSharpSeleniumFramework.pageObjects;
using CSharpSeleniumFramework.utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager.DriverConfigs.Impl;

namespace CSharpSeleniumFramework.tests
{
    public class E2E : Base
    {
        

        [Test, TestCaseSource("AddTestDataConfig")]
        //[TestCaseSource("AddTestDataConfig")]
        //[TestCase("rahulshettyacademy", "learning")]
        public void E2ETest(String un,String pd)
        {
            string[] expectedProducts = { "iphone X", "Blackberry" };
            string[] actualProducts = new string[2];
            LoginPage lp = new LoginPage(driver);
            ProductsPage productslist = lp.login(un,pd);
            productslist.WaitForElementLoad();
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            IList<IWebElement> products = productslist.getProducts();
            productslist.selectProducts(expectedProducts);

           //Click Checkout
            ShopPage sp = productslist.clickCheckourHeader();

            //checkout to shop page
            sp.WaitForProductsToLoad();

            IList<IWebElement> shopItems = sp.getShopItems();
            PurchasePage ps = sp.clickCheckout(actualProducts);
            Assert.AreEqual(expectedProducts, actualProducts); //Validating the items present in the checkout page are same as expected ones

            //Navigate to checkout(shop) page
            sp.clickCheckoutButton();

           //ps.purchaseProducts();
           String confirmtext = ps.purchaseProducts();
           StringAssert.Contains("Success", confirmtext);

        }

        public static IEnumerable<TestCaseData> AddTestDataConfig()
        {
            yield return new TestCaseData("rahulshettyacademy", "learning");
            yield return new TestCaseData("rahulshettyacademy", "learning");
            //yield return new TestCaseData("rahulshetty", "learning");
        }

    }
}
