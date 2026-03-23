using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using NUnit.Framework;
namespace UnitPro_SampleDriven
{
    [TestFixture]
    public class LoginPage : SampleDriven
    {
        [Test,Category("Regression Testing")]
        public void TC_LoginPass()
        {
            _driver.FindElement(By.Id("username")).SendKeys("nagalakshmin");
            _driver.FindElement(By.Id("password")).SendKeys("l@kshmin");
            _driver.FindElement(By.Id("login")).Click();
            DriverQuit();
        }
        [Test, Category("Smoke Testing")]
        public void TC_LoginFail()
        {
            _driver.FindElement(By.Id("username")).SendKeys("nagalakshmin");
            _driver.FindElement(By.Id("password")).SendKeys("lakshmin");
            _driver.FindElement(By.Id("login")).Click();
            DriverQuit();
        }
    }
}
