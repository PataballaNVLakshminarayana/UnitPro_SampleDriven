using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using NUnit.Framework;

namespace UnitPro_SampleDriven
{
    [TestFixture]
    public class SampleDriven
    {
        protected IWebDriver _driver;
        [SetUp]
        public void DriverInit()
        {
            _driver = new ChromeDriver();
            _driver.Navigate().GoToUrl("https://adactinhotelapp.com/");
            _driver.Manage().Window.Maximize();
        }
        [TearDown]
        public void DriverQuit()
        {
            if(_driver!=null)
            {
                _driver.Quit();
                _driver = null;
            }
        }
    }
}
