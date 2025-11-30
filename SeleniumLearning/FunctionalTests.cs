using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager.DriverConfigs.Impl;

namespace SeleniumLearning
{
    public class FunctionalTests
    {
        IWebDriver driver;
        [SetUp]
        public void StartBrowser()
        {
            //Chrome browser launch
            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();

            //Implicit wait
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

            driver.Manage().Window.Maximize();
            driver.Url = "https://rahulshettyacademy.com/loginpagePractise/";
        }

        [Test]
        public void dropdown()
        {
            IWebElement dropdown = driver.FindElement(By.CssSelector("select.form-control"));
            SelectElement d = new SelectElement(dropdown);
            d.SelectByIndex(0);
            d.SelectByValue("consult");
            //d.SelectByText("Teacher");

            //Radio Button
            IList<IWebElement> btns = driver.FindElements(By.CssSelector("input[type='radio']"));
            foreach (IWebElement button in btns)
            {
                if (button.GetAttribute("value").Equals("user"))
                {
                    button.Click();
                }

            }
            WebDriverWait wait = new WebDriverWait(driver,TimeSpan.FromSeconds(5));
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(By.Id("okayBtn")));

            driver.FindElement(By.Id("okayBtn")).Click();
            bool selected = driver.FindElement(By.Id("okayBtn")).Selected;
            Assert.That(selected, Is.False);
        }

        [TearDown]
        public void Quit()
        {
         //   driver.Quit();
        }
    }
}
