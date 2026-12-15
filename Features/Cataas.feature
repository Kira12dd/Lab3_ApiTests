Feature: Cataas API
  As a developer using the CATAAS (Cat as a Service) API
  I want to get information about cats
  So that I can use it in my application

  Scenario: Get a random cat
    When I request a random cat
    Then the response status code should be 200
    And the cat should have an id and an image mimetype

  Scenario: Get a random cat with a tag
    When I request a random cat with tag "cute"
    Then the response status code should be 200
    And the cat should have the tag "cute"

  Scenario: Get a list of cats
    When I request 5 cats from the catalog
    Then the response status code should be 200
    And I should receive exactly 5 cats

  Scenario: Get the list of tags
    When I request the list of tags
    Then the response status code should be 200
    And the list of tags should contain "cute"

  Scenario: Request a non-existing cat
    When I request a non-existing cat
    Then the response status code should be 404
