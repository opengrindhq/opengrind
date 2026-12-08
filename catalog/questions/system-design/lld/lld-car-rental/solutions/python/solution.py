from bookings import CANCELLED, Bookings
from fleet import Fleet
from pricing import Pricing


class CarRental:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.fleet = Fleet()
        self.bookings = Bookings(self.fleet)
        self.pricing = Pricing()

    def add_car(self, plate, car_class, branch):
        return self.fleet.add(plate, car_class, branch)

    def reserve(self, customer, car_class, branch, start, end):
        reservation = self.bookings.reserve(customer, car_class, branch, start, end)
        return "" if reservation is None else reservation.id

    def cancel(self, reservation):
        return self.bookings.cancel(reservation)

    def available(self, car_class, branch, start, end):
        return len(self.fleet.free_cars(car_class, branch, start, end))

    def set_rate(self, car_class, cents_per_day):
        self.pricing.set_rate(car_class, cents_per_day)

    def quote(self, reservation):
        found = self.bookings.get(reservation)
        if found is None or found.state == CANCELLED:
            return -1
        return self.pricing.quote(found.car.car_class, found.start, found.end)

    def set_weekend_percent(self, percent):
        self.pricing.set_weekend_percent(percent)

    def set_long_stay(self, min_days, percent_off):
        self.pricing.set_long_stay(min_days, percent_off)

    def pick_up(self, reservation, day):
        return self.bookings.pick_up(reservation, day)

    def return_car(self, reservation, branch):
        return self.bookings.return_car(reservation, branch)

    def location(self, plate):
        return self.fleet.location_of(plate)
