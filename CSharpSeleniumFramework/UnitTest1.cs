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

namespace CSharpSeleniumFramework
{
    public class UnitTest1
    {
        IWebDriver driver;
        [SetUp]
        public void StartBrowser()
        {
            //Chrome browser launch
            //new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            //driver = new ChromeDriver();

            //Firefox browser launch
            new WebDriverManager.DriverManager().SetUpDriver(new FirefoxConfig());
            driver = new FirefoxDriver();

            //Implicit wait
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

            driver.Manage().Window.Maximize();
            driver.Url = "https://rahulshettyacademy.com/loginpagePractise/";
        }

        [Test]
        public void E2ETest()
        {
            String[] expectedProducts = { "iphone X", "Blackberry" };
            String[] actualProducts = new String[2];
            driver.FindElement(By.Id("username")).SendKeys("rahulshettyacademy");
            driver.FindElement(By.Id("password")).SendKeys("learning");
            driver.FindElement(By.XPath("//div[@class='form-check-inline']//label[1]")).Click();
            driver.FindElement(By.CssSelector("input[value='Sign In']")).Click();

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.PartialLinkText("Checkout")));

            IList<IWebElement> products = driver.FindElements(By.TagName("app-card"));
            foreach (IWebElement product in products)
            {
                String text = product.FindElement(By.CssSelector(".card-title")).Text;
                TestContext.Progress.WriteLine(text);
                if (expectedProducts.Contains(text))
                {
                    product.FindElement(By.CssSelector(".card-footer button")).Click();
                }


            }

            //Click Checkout
            driver.FindElement(By.CssSelector(".btn-primary")).Click();

            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.PartialLinkText("iphone")));
            IList<IWebElement> checkoutProds = driver.FindElements(By.CssSelector("h4 a"));
            for (int i = 0; i < checkoutProds.Count; i++)
            {

                actualProducts[i] = checkoutProds[i].Text;
                TestContext.Progress.WriteLine(actualProducts[i]);
            }

            Assert.AreEqual(expectedProducts, actualProducts); //Validating the items present in the checkout page are same as expected ones

            //Navigate to checkout(shop) page
            driver.FindElement(By.CssSelector(".btn-success")).Click();
            driver.FindElement(By.Id("country")).SendKeys("ind");

            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.LinkText("India")));
            driver.FindElement(By.LinkText("India")).Click();
            driver.FindElement(By.CssSelector(".checkbox")).Click();
            driver.FindElement(By.CssSelector(".btn-success")).Click();
            String confirmtext = driver.FindElement(By.CssSelector(".alert-success")).Text;
            StringAssert.Contains("Success", confirmtext);


        }

        [TearDown]
        public void quit()
        {
            driver.Quit();
        }
    }
}
