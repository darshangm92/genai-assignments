const { Builder, By, until } = require('selenium-webdriver');
const assert = require('assert');

describe('Leaftaps Automated Tests', function () {
  this.timeout(30000);
  let driver;

  beforeEach(async () => {
    driver = await new Builder().forBrowser('chrome').build();
  });

  afterEach(async () => {
    await driver.quit();
  });

  // TC-001: Login with valid credentials
  it('TC-001 - Login with valid credentials', async () => {
    // Navigate to login page
    await driver.get('https://leaftaps.com/opentaps/control/login');

    // Enter username
    const usernameField = await driver.wait(
      until.elementLocated(By.id('username')),
      10000
    );
    await usernameField.clear();
    await usernameField.sendKeys('valid_user');
    // Verify username is displayed in the field
    const enteredUsername = await usernameField.getAttribute('value');
    assert.strictEqual(enteredUsername, 'valid_user');

    // Enter password
    const passwordField = await driver.wait(
      until.elementLocated(By.id('password')),
      10000
    );
    await passwordField.clear();
    await passwordField.sendKeys('valid_password');
    // Verify password characters are masked (type attribute is password)
    const typeAttr = await passwordField.getAttribute('type');
    assert.strictEqual(typeAttr, 'password');

    // Click Login button
    const loginBtn = await driver.wait(
      until.elementLocated(By.css('#login > p:nth-of-type(3) > input')),
      10000
    );
    await loginBtn.click();

    // Verify redirection to main page (URL contains /control/main)
    await driver.wait(
      async () => (await driver.getCurrentUrl()).includes('/control/main'),
      10000
    );
    const currentUrl = await driver.getCurrentUrl();
    assert.ok(
      currentUrl.includes('/control/main'),
      `Expected URL to contain /control/main but got ${currentUrl}`
    );
  });

  // TC-002: Navigate to CRM/SFA after successful login
  it('TC-002 - Navigate to CRM/SFA after successful login', async () => {
    // Precondition: user is logged in – navigate directly to main page
    await driver.get('https://leaftaps.com/opentaps/control/main');

    // Click the "CRM/SFA" link
    const crmLink = await driver.wait(
      until.elementLocated(By.css('#label > a')),
      10000
    );
    await crmLink.click();

    // Verify navigation to CRM/SFA main page (URL contains /crmsfa/control/main)
    await driver.wait(
      async () => (await driver.getCurrentUrl()).includes('/crmsfa/control/main'),
      10000
    );
    const crmUrl = await driver.getCurrentUrl();
    assert.ok(
      crmUrl.includes('/crmsfa/control/main'),
      `Expected URL to contain /crmsfa/control/main but got ${crmUrl}`
    );

    // Verify page title contains "CRM/SFA"
    const title = await driver.getTitle();
    assert.ok(
      title.includes('CRM/SFA'),
      `Expected title to contain "CRM/SFA" but got "${title}"`
    );
  });

  // TC-004: Login with invalid username
  it('TC-004 - Login with invalid username', async () => {
    // Navigate to login page
    await driver.get('https://leaftaps.com/opentaps/control/login');

    // Enter invalid username
    const usernameField = await driver.wait(
      until.elementLocated(By.id('username')),
      10000
    );
    await usernameField.clear();
    await usernameField.sendKeys('invalid_user');
    const enteredUsername = await usernameField.getAttribute('value');
    assert.strictEqual(enteredUsername, 'invalid_user');

    // Enter valid password
    const passwordField = await driver.wait(
      until.elementLocated(By.id('password')),
      10000
    );
    await passwordField.clear();
    await passwordField.sendKeys('valid_password');
    const typeAttr = await passwordField.getAttribute('type');
    assert.strictEqual(typeAttr, 'password');

    // Click Login button
    const loginBtn = await driver.wait(
      until.elementLocated(By.css('#login > p:nth-of-type(3) > input')),
      10000
    );
    await loginBtn.click();

    // TODO: locator not captured for error message displayed after failed login
  });

  // TC-010: Password field masks input characters
  it('TC-010 - Password field masks input characters', async () => {
    // Navigate to login page
    await driver.get('https://leaftaps.com/opentaps/control/login');

    // Click the "Password" field to focus
    const passwordField = await driver.wait(
      until.elementLocated(By.id('password')),
      10000
    );
    await passwordField.click();

    // Type "any_secret" into the field
    await passwordField.sendKeys('any_secret');

    // Verify that the input type remains "password" (characters masked)
    const typeAttr = await passwordField.getAttribute('type');
    assert.strictEqual(typeAttr, 'password');

    // Hover over the field (no tooltip reveals the password)
    const actions = driver.actions({ bridge: true });
    await actions.move({ origin: passwordField }).perform();

    // TODO: locator not captured for tooltip verification (no plain‑text display)
  });

  // TC-012: Login page served over HTTPS
  it('TC-012 - Login page served over HTTPS', async () => {
    // Navigate to the login page via HTTPS
    await driver.get('https://leaftaps.com/opentaps/control/login');

    // Verify the page loads (URL scheme is https)
    const currentUrl = await driver.getCurrentUrl();
    assert.ok(
      currentUrl.startsWith('https://'),
      `Expected URL scheme to be https but got ${currentUrl}`
    );

    // TODO: locator not captured for security lock icon verification
  });
});
