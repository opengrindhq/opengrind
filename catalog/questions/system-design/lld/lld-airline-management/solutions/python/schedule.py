from fares import Flex, Saver
from flights import Flight
from models import CABINS, Aircraft


class Schedule:
    """Knows the aircraft models and the flights, and runs every rule for who may be booked."""

    def __init__(self):
        self.aircraft = {}
        self.flights = {}
        self.fare_rules = {"flex": Flex(), "saver": Saver()}

    def add_aircraft(self, model, business_rows, economy_rows):
        if not model or model in self.aircraft or business_rows < 0 or economy_rows < 0:
            return False
        self.aircraft[model] = Aircraft(model, business_rows, economy_rows)
        return True

    def add_flight(self, flight_id, model):
        aircraft = self.aircraft.get(model)
        if not flight_id or flight_id in self.flights or aircraft is None:
            return False
        self.flights[flight_id] = Flight(flight_id, aircraft)
        return True

    def book(self, flight_id, passenger, cabin, fare_type):
        flight = self.flights.get(flight_id)
        if flight is None or not passenger or cabin not in CABINS:
            return None
        if fare_type is None:
            return flight.book(passenger, cabin, "", 0)
        price = flight.price(cabin, fare_type)
        return None if price == 0 else flight.book(passenger, cabin, fare_type, price)

    def booking_of(self, flight_id, passenger):
        flight = self.flights.get(flight_id)
        return None if flight is None else flight.bookings.get(passenger)

    def free_count(self, flight_id, cabin):
        flight = self.flights.get(flight_id)
        return 0 if flight is None else flight.free_count(cabin)

    def set_fare(self, flight_id, cabin, fare_type, cents):
        flight = self.flights.get(flight_id)
        if flight is None or cabin not in CABINS or fare_type not in self.fare_rules or cents <= 0:
            return False
        flight.set_fare(cabin, fare_type, cents)
        return True

    def cancel(self, flight_id, passenger):
        flight = self.flights.get(flight_id)
        return None if flight is None else flight.cancel(passenger)

    def refund(self, booking):
        rule = self.fare_rules.get(booking.fare_type)
        return 0 if rule is None else rule.refund(booking.paid)

    def swap_aircraft(self, flight_id, model):
        flight = self.flights.get(flight_id)
        aircraft = self.aircraft.get(model)
        if flight is None or aircraft is None or not flight.reseat(aircraft):
            return -1
        return len(flight.bookings)
