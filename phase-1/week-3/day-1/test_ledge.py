import pytest
from selenium import webdriver
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC
from selenium.webdriver.common.action_chains import ActionChains


@pytest.fixture
def driver():
    driver = webdriver.Chrome()  # Selenium Manager resolves driver
    driver.maximize_window()
    yield driver
    driver.quit()


# TC-001: Login with valid credentials
def test_TC_001_login_with_valid_credentials(driver):
    driver.get("https://leaftaps.com/opentaps/control/login")
    wait = WebDriverWait(driver, 10)

    # Step 1 – enter username
    username = wait.until(EC.visibility_of_element_located((By.ID, "username")))
    username.clear()
    username.send_keys("valid_user")
    assert username.get_attribute("value") == "valid_user"

    # Step 2 – enter password
    password = wait.until(EC.visibility_of_element_located((By.ID, "password")))
    password.clear()
    password.send_keys("valid_password")
    # password characters are masked
    assert password.get_attribute("type") == "password"

    # Step 3 – click Login
    login_btn = wait.until(
        EC.element_to_be_clickable((By.CSS_SELECTOR, "#login > p:nth-of-type(3) > input"))
    )
    login_btn.click()

    # Expected – redirected to main page
    wait.until(EC.url_contains("/control/main"))
    assert "/control/main" in driver.current_url


# TC-002: Navigate to CRM/SFA after successful login
def test_TC_002_navigate_to_crm_sfa_after_successful_login(driver):
    driver.get("https://leaftaps.com/opentaps/control/login")
    wait = WebDriverWait(driver, 10)

    # Login (reuse steps from TC-001)
    username = wait.until(EC.visibility_of_element_located((By.ID, "username")))
    username.clear()
    username.send_keys("valid_user")
    password = wait.until(EC.visibility_of_element_located((By.ID, "password")))
    password.clear()
    password.send_keys("valid_password")
    login_btn = wait.until(
        EC.element_to_be_clickable((By.CSS_SELECTOR, "#login > p:nth-of-type(3) > input"))
    )
    login_btn.click()
    wait.until(EC.url_contains("/control/main"))

    # Step 1 – click the "CRM/SFA" link
    crm_link = wait.until(
        EC.element_to_be_clickable((By.CSS_SELECTOR, "#label > a"))
    )
    crm_link.click()

    # Expected – navigates to CRM/SFA main page
    wait.until(EC.url_contains("/crmsfa/control/main"))
    assert "/crmsfa/control/main" in driver.current_url

    # Step 2 – verify page title contains "CRM/SFA"
    assert "CRM/SFA" in driver.title


# TC-004: Login with invalid username
def test_TC_004_login_with_invalid_username(driver):
    driver.get("https://leaftaps.com/opentaps/control/login")
    wait = WebDriverWait(driver, 10)

    # Step 1 – enter invalid username
    username = wait.until(EC.visibility_of_element_located((By.ID, "username")))
    username.clear()
    username.send_keys("invalid_user")
    assert username.get_attribute("value") == "invalid_user"

    # Step 2 – enter password
    password = wait.until(EC.visibility_of_element_located((By.ID, "password")))
    password.clear()
    password.send_keys("valid_password")
    assert password.get_attribute("type") == "password"

    # Step 3 – click Login
    login_btn = wait.until(
        EC.element_to_be_clickable((By.CSS_SELECTOR, "#login > p:nth-of-type(3) > input"))
    )
    login_btn.click()

    # Expected – error message displayed
    # TODO: locator not captured for error message element


# TC-010: Password field masks input characters
def test_TC_010_password_field_masks_input_characters(driver):
    driver.get("https://leaftaps.com/opentaps/control/login")
    wait = WebDriverWait(driver, 10)

    # Step 1 – click the Password field
    password = wait.until(EC.element_to_be_clickable((By.ID, "password")))
    password.click()
    # focus received – implicit by click

    # Step 2 – type "any_secret"
    password.send_keys("any_secret")
    # Verify masking via input type
    assert password.get_attribute("type") == "password"

    # Step 3 – hover over the field to ensure no tooltip reveals the password
    ActionChains(driver).move_to_element(password).perform()
    # TODO: locator not captured for potential tooltip that might reveal the password


# TC-012: Login page served over HTTPS
def test_TC_012_login_page_served_over_https(driver):
    driver.get("https://leaftaps.com/opentaps/control/login")
    wait = WebDriverWait(driver, 10)

    # Step 1 – page loads (implicit wait above)

    # Step 2 – check URL scheme is https
    assert driver.current_url.startswith("https://")

    # Step 3 – inspect the security lock icon
    # TODO: locator not captured for security lock icon element
