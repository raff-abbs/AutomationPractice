using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.DevTools.V140.Emulation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunrisePractice
{
    internal class Program
    {
       


        static void Main(string[] args)
        {
            IWebDriver driver = new ChromeDriver();
            driver.Url = "https://test.e-flow.app/public/login";
            driver.Manage().Window.Maximize();
            driver.Manage ().Timeouts().ImplicitWait=TimeSpan.FromSeconds(10);  
            //driver.Navigate().GoToUrl("https://test.e-flow.app/public/login");
            //Console.WriteLine(driver.Title);
            //Console.ReadLine();
            var username = driver.FindElement(By.XPath("//input[@id='Username']"));
            username.SendKeys("testuser1");
            var nextbutton = driver.FindElement(By.XPath("//*[@id='next-button']"));
            nextbutton.Click();
            var password = driver.FindElement(By.XPath("//input[@id='Password']"));
            password.SendKeys("5unri5e!");
            var loginbutton = driver.FindElement(By.XPath("//*[@id='login-button']"));
            loginbutton.Click();
            if (driver.FindElement(By.XPath("//*[@title='Home']")).Displayed)
            {

                Console.WriteLine("Passed");

 
            }
            else
            {
                Console.WriteLine("Failed");
            }



            //driver.Close();







        }
    }
}
