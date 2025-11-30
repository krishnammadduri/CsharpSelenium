using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager.DriverConfigs.Impl;

namespace SeleniumLearning
{
    public class AlertsDemo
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
            driver.Url = "https://rahulshettyacademy.com/AutomationPractice//";
        }

        [Test]
        public void Alerts()
        {
            String name = "krishnam";
            driver.FindElement(By.CssSelector("#name")).SendKeys(name);
            driver.FindElement(By.CssSelector("#confirmbtn")).Click();
            String popuptext = driver.SwitchTo().Alert().Text;
            TestContext.Progress.WriteLine(popuptext);
            driver.SwitchTo().Alert().Accept();
            StringAssert.Contains(name, popuptext);

        }
        [Test]
        public void autosuggestivedropdown()
        {
            driver.FindElement(By.Id("autocomplete")).SendKeys("Ind");
            IList<IWebElement> options = driver.FindElements(By.CssSelector(".ui-menu-item"));
            foreach (IWebElement option in options)
            {
                if (option.Text.Equals("India"))
                {
                    option.Click();
                }
            }
            TestContext.Progress.WriteLine(driver.FindElement(By.Id("autocomplete")).GetAttribute("value"));
        }
        [Test]
        public void actiondemo()
        {
            Actions a = new Actions(driver);
            //driver.Url = "https://rahulshettyacademy.com/";
            //a.MoveToElement(driver.FindElement(By.CssSelector("a.dropdown-toggle"))).Perform();
            //driver.FindElement(By.XPath("//ul[@class='dropdown-menu']/li[1]/a")).Click();
            //a.MoveToElement(driver.FindElement(By.XPath("//ul[@class='dropdown-menu']/li[2]/a"))).Click().Perform();

            //Handling frames
            //Scroll
            IWebElement framescroll = driver.FindElement(By.Id("courses-iframe"));
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].scrollIntoView(true);", framescroll);

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            driver.SwitchTo().Frame(framescroll);
            wait.Until(
            SeleniumExtras.WaitHelpers.ExpectedConditions.InvisibilityOfElementLocated(By.CssSelector(".preloader")));
                          
            driver.FindElement(By.PartialLinkText("All Access")).Click();
            TestContext.Progress.WriteLine(driver.FindElement(By.CssSelector("h1")).Text);

            driver.SwitchTo().DefaultContent();
            TestContext.Progress.WriteLine(driver.FindElement(By.CssSelector("h1")).Text);

            //drag and drop
            driver.Url = "https://demoqa.com/droppable";
            IWebElement source = driver.FindElement(By.Id("draggable"));
            IWebElement dest = driver.FindElement(By.Id("droppable"));
            a.DragAndDrop(source, dest).Perform();
        }

            [TearDown]
            public void TeardownBrowser()
            {
               // driver.Quit();
            }
        }
    }

