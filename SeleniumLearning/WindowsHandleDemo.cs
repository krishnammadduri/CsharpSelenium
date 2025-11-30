using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager.DriverConfigs.Impl;

namespace SeleniumLearning
{
    public class WindowsHandleDemo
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
        public void windowshandle()
        {
            String email = "mentor@rahulshettyacademy.com";
            String mainwindow = driver.CurrentWindowHandle;
            TestContext.Progress.WriteLine(mainwindow);
            //click on the blinking text
            driver.FindElement(By.CssSelector(".blinkingText")).Click();
            TestContext.Progress.WriteLine(driver.WindowHandles.Count);
            String childwindow = driver.WindowHandles[1];
            driver.SwitchTo().Window(childwindow);
            TestContext.Progress.WriteLine(driver.FindElement(By.CssSelector(".red")).Text);
            String text = driver.FindElement(By.CssSelector(".red")).Text;
            String[] splittedText = text.Split("at");
            String[] finalsplitText = splittedText[1].Trim().Split(" ");
            TestContext.Progress.WriteLine(finalsplitText[0]);
            Assert.AreEqual(email, finalsplitText[0]);

            driver.SwitchTo().Window(mainwindow);
            driver.FindElement(By.Id("username")).SendKeys(finalsplitText[0]);

        }
    }
}
