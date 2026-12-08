from models import CABINS, Booking


class Flight:
    """One flight: its own seats, its prices and its bookings in the order they were made."""

    def __init__(self, flight_id, aircraft):
        self.id = flight_id
        self.aircraft = aircraft
        self.seats = aircraft.make_seats()
        self.bookings = {}
        self.fares = {}

    def first_free(self, cabin):
        return next((s for s in self.seats if s.cabin == cabin and not s.taken), None)

    def free_count(self, cabin):
        return sum(1 for s in self.seats if s.cabin == cabin and not s.taken)

    def set_fare(self, cabin, fare_type, cents):
        self.fares[f"{cabin}/{fare_type}"] = cents

    def price(self, cabin, fare_type):
        return self.fares.get(f"{cabin}/{fare_type}", 0)

    def book(self, passenger, cabin, fare_type, paid):
        if passenger in self.bookings:
            return None
        seat = self.first_free(cabin)
        if seat is None:
            return None
        seat.taken = True
        self.bookings[passenger] = Booking(passenger, seat, fare_type, paid)
        return self.bookings[passenger]

    def cancel(self, passenger):
        booking = self.bookings.pop(passenger, None)
        if booking is not None:
            booking.seat.taken = False
        return booking

    def reseat(self, aircraft):
        new_seats = aircraft.make_seats()
        for cabin in CABINS:
            need = sum(1 for b in self.bookings.values() if b.seat.cabin == cabin)
            room = sum(1 for s in new_seats if s.cabin == cabin)
            if need > room:
                return False
        self.aircraft = aircraft
        self.seats = new_seats
        for booking in self.bookings.values():
            seat = self.first_free(booking.seat.cabin)
            seat.taken = True
            booking.seat = seat
        return True
