Feature: Employee API

  Scenario: Get all employees
    Given I send a GET request to retrieve all employees
    Then the API response status code should be 200
    And the API response should contain employee data


   Scenario: Get employee with invalid ID
    Given I send a GET request for employee ID "0"
    Then the API response status code should be 400
