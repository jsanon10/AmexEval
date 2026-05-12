Feature: Example and IANA Navigation



  Background:
    Given I navigate to the Example website
    Then the page title should be "Example Domain"
    When I click the Learn More link

 #===========================================================

  Scenario: Verify navigation to the IANA home page
    When I navigate to the IANA home page using the IANA logo
    Then the IANA page should contain links

  Scenario: Verify IANA search returns zero results
    When I navigate to the IANA home page using the IANA logo
    And I search IANA for "126.0.0.1"
    Then the IANA search should return zero results

  Scenario: Verify IANA search returns results
    When I navigate to the IANA home page using the IANA logo
    And I search IANA for "DNS"
    Then the IANA search should return results