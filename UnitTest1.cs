using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace PruebasVentaMax;

public class SistemaVentasTest
{
    IWebDriver driver;

    [SetUp]
    public void Setup()
    {
        var options = new ChromeOptions();
        options.AddArgument("--disable-blink-features=AutomationControlled");

        driver = new ChromeDriver(options);
        driver.Manage().Window.Maximize();
    }

    [Test]
    public void FlujoCompraSimple()
    {
        // 1. Ir a la tienda
        driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        Thread.Sleep(4000);

        // 2. Login
        driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
        driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        driver.FindElement(By.Id("login-button")).Click();
        Thread.Sleep(5000);

        // 3. Agregar producto directamente
        driver.FindElement(By.Id("add-to-cart-sauce-labs-backpack")).Click();
        Thread.Sleep(3000);

        // 4. Ir al carrito
        driver.FindElement(By.ClassName("shopping_cart_link")).Click();
        Thread.Sleep(4000);

        // 5. Validar producto
        Assert.That(driver.PageSource, Does.Contain("Sauce Labs Backpack"));
    }

    [TearDown]
    public void Close()
    {
        if (driver != null)
        {
            Thread.Sleep(5000);
            driver.Quit();
            driver.Dispose();
        }
    }
}