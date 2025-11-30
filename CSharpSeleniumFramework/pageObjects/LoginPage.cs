using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpSeleniumFramework.pageObjects
{
    public class LoginPage
    {
        private IWebDriver driver;
        public LoginPage(IWebDriver driver) 
        
        {
            this.driver = driver;
            PageFactory.InitElements(driver, this);
        
        }


        [FindsBy(How=How.Id, Using = "username")]
        private IWebElement username;

        [FindsBy(How = How.Id, Using = "password")]
        private IWebElement password;

        [FindsBy(How = How.XPath, Using = "//div[@class='form-check-inline']//label[1]")]
        private IWebElement checkbox;

        [FindsBy(How = How.CssSelector, Using = "input[value='Sign In']")]
        private IWebElement signinbutton;

        public IWebElement getUsername()
        {
           return username;
        }

        public IWebElement getPassword()
        {
            return password;
        }

        public IWebElement getCheckbox()
        {
            return checkbox;
        }

        public IWebElement getSigninButton()
        {
            return signinbutton;
        }


        public ProductsPage login(String usr,String pwd)
        {
            username.SendKeys(usr);
            password.SendKeys(pwd);
            checkbox.Click();
            signinbutton.Click();
            return new ProductsPage(driver);
        }
    }
}

