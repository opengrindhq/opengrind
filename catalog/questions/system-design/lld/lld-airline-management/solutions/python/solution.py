from schedule import Schedule


class Airline:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.schedule = Schedule()

    def add_aircraft(self, model, business_rows, economy_rows):
        return self.schedule.add_aircraft(model, business_rows, economy_rows)

    def add_flight(self, flight, model):
        return self.schedule.add_flight(flight, model)

    def book(self, flight, passenger, cabin):
        return self._seat_name(self.schedule.book(flight, passenger, cabin, None))

    def free_seats(self, flight, cabin):
        return self.schedule.free_count(flight, cabin)

    def seat_of(self, flight, passenger):
        return self._seat_name(self.schedule.booking_of(flight, passenger))

    def set_fare(self, flight, cabin, fare_type, cents):
        return self.schedule.set_fare(flight, cabin, fare_type, cents)

    def book_fare(self, flight, passenger, cabin, fare_type):
        return self._seat_name(self.schedule.book(flight, passenger, cabin, fare_type))

    def fare_paid(self, flight, passenger):
        booking = self.schedule.booking_of(flight, passenger)
        return -1 if booking is None else booking.paid

    def cancel(self, flight, passenger):
        booking = self.schedule.cancel(flight, passenger)
        return -1 if booking is None else self.schedule.refund(booking)

    def swap_aircraft(self, flight, model):
        return self.schedule.swap_aircraft(flight, model)

    @staticmethod
    def _seat_name(booking):
        return "" if booking is None else booking.seat.name
