using AngleSharp.Css;
using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V141.CSS;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager.DriverConfigs.Impl;

namespace SeleniumLearning
{
    public class Sorting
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
            driver.Url = "https://rahulshettyacademy.com/seleniumPractise/#/offers";
        }

        [Test]
        public void Sort()
        {
            ArrayList a = new ArrayList();
           IWebElement dropdown =  driver.FindElement(By.Id("page-menu"));
          SelectElement d = new SelectElement(dropdown);
            d.SelectByValue("20");

            //1. Get the Veggies in a list
            IList<IWebElement> veggies =  driver.FindElements(By.XPath("//tbody/tr/td[1]"));
            foreach(IWebElement veggie in veggies)
            {
                a.Add(veggie.Text);
            }
            TestContext.Progress.WriteLine("***********Veggies Before sorting***********");

            foreach (String element in a)
            {
                TestContext.Progress.WriteLine(element);
            }

            //2. Sort the vegetable in a list
            TestContext.Progress.WriteLine("***********Veggies After sorting***********");
            a.Sort();
            foreach (String element in a)
            {
                TestContext.Progress.WriteLine(element);

            }

            //3. Click on the Vegetable field to sort in an application
            driver.FindElement(By.CssSelector("th[aria-label*='fruit name']")).Click();

            //4. Get the Veggies in a list after step3
            ArrayList b = new ArrayList();
            IList<IWebElement> sortedveggies = driver.FindElements(By.XPath("//tbody/tr/td[1]"));
            foreach (IWebElement veg in sortedveggies)
            {
                b.Add(veg.Text);
            }

            foreach (String element in b)
            {
                TestContext.Progress.WriteLine(element);
            }
            
            Assert.AreEqual(a,b); 


        }
    }
}

