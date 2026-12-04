using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;

namespace LeaftapsTests
{
    [TestFixture]
    public class LeaftapsAutomation
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private const string LoginUrl = "https://leaftaps.com/opentaps/control/login";
        private const string MainUrlFragment = "/control/main";
        private const string CrmSfaUrlFragment = "/crmsfa/control/main";

        [SetUp]
        public void SetUp()
        {
            driver = new ChromeDriver(); // Selenium Manager resolves driver
            driver.Manage().Window.Maximize();
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }

        // TC-001: Login with valid credentials
        [Test]
        public void TC_001_LoginWithValidCredentials()
        {
            driver.Navigate().GoToUrl(LoginUrl);

            var usernameField = wait.Until(d => d.FindElement(By.Id("username")));
            usernameField.Clear();
            usernameField.SendKeys("valid_user");
            Assert.That(usernameField.GetAttribute("value"), Is.EqualTo("valid_user"));

            var passwordField = wait.Until(d => d.FindElement(By.Id("password")));
            passwordField.Clear();
            passwordField.SendKeys("valid_password");
            // Verify that the field masks characters by checking the input type
            Assert.That(passwordField.GetAttribute("type"), Is.EqualTo("password"));

            var loginButton = wait.Until(d => d.FindElement(By.CssSelector("#login > p:nth-of-type(3) > input")));
            loginButton.Click();

            // Wait for navigation to main page
            wait.Until(d => d.Url.Contains(MainUrlFragment));
            Assert.That(driver.Url, Does.Contain(MainUrlFragment));
        }

        // TC-002: Navigate to CRM/SFA after successful login
        [Test]
        public void TC_002_NavigateToCrmSfaAfterLogin()
        {
            // Perform login first (reuse steps from TC-001)
            driver.Navigate().GoToUrl(LoginUrl);
            wait.Until(d => d.FindElement(By.Id("username"))).SendKeys("valid_user");
            wait.Until(d => d.FindElement(By.Id("password"))).SendKeys("valid_password");
            wait.Until(d => d.FindElement(By.CssSelector("#login > p:nth-of-type(3) > input"))).Click();

            // Ensure we are on the main page
            wait.Until(d => d.Url.Contains(MainUrlFragment));

            // Click the "CRM/SFA" link
            var crmLink = wait.Until(d => d.FindElement(By.CssSelector("#label > a")));
            crmLink.Click();

            // Verify navigation to CRM/SFA main page
            wait.Until(d => d.Url.Contains(CrmSfaUrlFragment));
            Assert.That(driver.Url, Does.Contain(CrmSfaUrlFragment));

            // Verify page title contains "CRM/SFA"
            wait.Until(d => d.Title.Contains("CRM/SFA"));
            Assert.That(driver.Title, Does.Contain("CRM/SFA"));
        }

        // TC-004: Login with invalid username
        [Test]
        public void TC_004_LoginWithInvalidUsername()
        {
            driver.Navigate().GoToUrl(LoginUrl);

            var usernameField = wait.Until(d => d.FindElement(By.Id("username")));
            usernameField.Clear();
            usernameField.SendKeys("invalid_user");
            Assert.That(usernameField.GetAttribute("value"), Is.EqualTo("invalid_user"));

            var passwordField = wait.Until(d => d.FindElement(By.Id("password")));
            passwordField.Clear();
            passwordField.SendKeys("valid_password");
            Assert.That(passwordField.GetAttribute("type"), Is.EqualTo("password"));

            var loginButton = wait.Until(d => d.FindElement(By.CssSelector("#login > p:nth-of-type(3) > input")));
            loginButton.Click();

            // TODO: locator not captured for error message displayed after failed login
        }

        // TC-010: Password field masks input characters
        [Test]
        public void TC_010_PasswordFieldMasksInput()
        {
            driver.Navigate().GoToUrl(LoginUrl);

            var passwordField = wait.Until(d => d.FindElement(By.Id("password")));

            // Click to focus
            passwordField.Click();
            Assert.That(passwordField, Is.EqualTo(driver.SwitchTo().ActiveElement()));

            // Type secret
            passwordField.SendKeys("any_secret");

            // Verify the input type is password (masking)
            Assert.That(passwordField.GetAttribute("type"), Is.EqualTo("password"));

            // Hover over the field
            new Actions(driver).MoveToElement(passwordField).Perform();

            // TODO: locator not captured for tooltip that could reveal the password
        }

        // TC-012: Login page served over HTTPS
        [Test]
        public void TC_012_LoginPageServedOverHttps()
        {
            driver.Navigate().GoToUrl(LoginUrl);

            // Verify page loads (URL is reachable)
            wait.Until(d => d.Url.StartsWith("https://"));
            Assert.That(driver.Url, Does.StartWith("https://"));

            // Verify scheme is https
            Uri currentUri = new Uri(driver.Url);
            Assert.That(currentUri.Scheme, Is.EqualTo("https"));

            // TODO: locator not captured for security lock icon indicating a secure connection
        }
    }
}
