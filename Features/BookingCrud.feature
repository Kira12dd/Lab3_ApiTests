@booker
Feature: Booking CRUD
  As a client of the Restful Booker API
  I want to create, read, update and delete bookings
  So that I can manage hotel reservations

  Background:
    Given the Restful Booker API is available

  # ---------- CREATE ----------
  Scenario Outline: Create a new booking
    When I create a new booking for "<firstName>" "<lastName>"
    Then the response status code should be 200
    And the response should contain a booking id
    And the returned booking should match the expected data

    Examples:
      | firstName | lastName |
      | Harry     | Potter   |
      | Hermione  | Granger  |
      | Ron       | Weasley  |

  # ---------- READ ----------
  Scenario: Read an existing booking by id
    Given a booking exists for "Albus" "Dumbledore"
    When I request the booking by its id
    Then the response status code should be 200
    And the returned booking should match the expected data

  Scenario: Created booking appears in the list of bookings
    Given a booking exists for "Neville" "Longbottom"
    When I request the list of all bookings
    Then the response status code should be 200
    And the list of bookings should contain my booking

  Scenario: Read a booking that does not exist
    When I request a booking with id 999999999
    Then the response status code should be 404

  # ---------- UPDATE ----------
  Scenario: Fully update a booking
    Given I am authorized as admin
    And a booking exists for "Draco" "Malfoy"
    When I update the booking with first name "Lucius" and last name "Malfoy"
    Then the response status code should be 200
    And the returned booking should match the expected data

  Scenario: Partially update a booking
    Given I am authorized as admin
    And a booking exists for "Luna" "Lovegood"
    When I change only the last name of the booking to "Scamander"
    Then the response status code should be 200
    And the returned booking should match the expected data

  Scenario: Update a booking without authorization
    Given a booking exists for "Severus" "Snape"
    When I update the booking without authorization
    Then the response status code should be 403

  # ---------- DELETE ----------
  Scenario: Delete a booking
    Given I am authorized as admin
    And a booking exists for "Sirius" "Black"
    When I delete the booking
    Then the response status code should be 201
    And the booking should no longer exist

  Scenario: Delete a booking without authorization
    Given a booking exists for "Bellatrix" "Lestrange"
    When I delete the booking without authorization
    Then the response status code should be 403
    And the booking should still exist