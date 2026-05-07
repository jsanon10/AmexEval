Feature: Example Home Page


  Scenario: Verify Example.com and perform IANA searches
    Given I navigate to the Example website
    Then the page title should be "Example Domain"
    When I click the Learn More link
    And I navigate to the IANA home page using the IANA logo
    When I search IANA for "DNS"
    Then the IANA search should return results