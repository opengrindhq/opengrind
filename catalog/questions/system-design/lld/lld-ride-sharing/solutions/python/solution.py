from dispatch import Dispatch
from fares import Tariff
from fleet import Fleet


class RideShare:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.fleet = Fleet()
        self.tariff = Tariff()
        self.dispatch = Dispatch(self.fleet, self.tariff)

    def add_driver(self, driver, x, y):
        return self.fleet.add(driver, x, y)

    def go_offline(self, driver):
        return self.fleet.go_offline(driver)

    def move(self, driver, x, y):
        return self.fleet.move(driver, x, y)

    def request(self, rider, x, y):
        trip = self.dispatch.request(rider, x, y)
        return "" if trip is None else trip.id

    def driver_of(self, trip):
        found = self.dispatch.find(trip)
        return "" if found is None else found.driver.name

    def pick_up(self, trip, at):
        return self.dispatch.pick_up(trip, at)

    def drop_off(self, trip, at):
        return self.dispatch.drop_off(trip, at)

    def cancel(self, trip):
        return self.dispatch.cancel(trip)

    def trip_state(self, trip):
        found = self.dispatch.find(trip)
        return "" if found is None else found.state

    def set_rates(self, base_cents, cents_per_unit, cents_per_minute):
        self.tariff.set_rates(base_cents, cents_per_unit, cents_per_minute)

    def distance(self, trip):
        found = self.dispatch.find(trip)
        return -1 if found is None else found.distance

    def fare(self, trip):
        found = self.dispatch.find(trip)
        return -1 if found is None else found.fare

    def arrive(self, trip, at):
        return self.dispatch.arrive(trip, at)

    def set_waiting(self, free_minutes, cents_per_minute):
        self.tariff.set_waiting(free_minutes, cents_per_minute)
