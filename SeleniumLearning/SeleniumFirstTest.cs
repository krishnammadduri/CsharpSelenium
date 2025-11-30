using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using System.Text;
using WebDriverManager.DriverConfigs.Impl;

namespace SeleniumLearning
{
    public class SeleniumFirstTest
    {
        IWebDriver driver;

        [SetUp]
        public void StartBrowser()
        {
            //Chrome browser launch
            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver =   new ChromeDriver();

            //Implicit wait
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

            //Firefox browser launch
            // new WebDriverManager.DriverManager().SetUpDriver(new FirefoxConfig());
            // driver = new FirefoxDriver();

            //IE browser launch
            //new WebDriverManager.DriverManager().SetUpDriver(new EdgeConfig());
            //driver = new EdgeDriver();

            driver.Manage().Window.Maximize();
            driver.Url = "https://rahulshettyacademy.com/loginpagePractise/";
        }

       /* [Test]
        public void Test1()
        {
            driver.Url = "https://rahulshettyacademy.com/loginpagePractise/";
            Console.WriteLine(driver.Title);

        }*/

        [Test]
        public void Locators()
        {
            driver.FindElement(By.Id("username")).SendKeys("krishnam");
            driver.FindElement(By.Id("username")).Clear();
            driver.FindElement(By.Name("username")).SendKeys("kirs");
            driver.FindElement(By.Id("password")).SendKeys("1234");
            driver.FindElement(By.CssSelector("input[value='Sign In']")).Click();
            //Thread.Sleep(3000);

            //explicit wait to identify the Sign In value on Sign button, after the "Incorrect Username/password" error is disappeared
            WebDriverWait wait = new WebDriverWait(driver,TimeSpan.FromSeconds(5));
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.TextToBePresentInElementValue(driver.FindElement(By.Id("signInBtn")), "Sign In"));

            String errorMessage = driver.FindElement(By.ClassName("alert-danger")).Text;
            TestContext.Progress.WriteLine(errorMessage);

            //To identify the link text
            IWebElement linkText = driver.FindElement(By.LinkText("Free Access to InterviewQues/ResumeAssistance/Material"));
            String hrefAttr = linkText.GetAttribute("href"); //will grab the text of the link
            TestContext.Progress.WriteLine(hrefAttr);
            String expectedurl = "https://rahulshettyacademy.com/documents-request";
            Assert.AreEqual(hrefAttr, expectedurl); 


        }

        [TearDown]
        public void tearDownBrowser()
        {
            driver.Quit();
        }


    }
}
