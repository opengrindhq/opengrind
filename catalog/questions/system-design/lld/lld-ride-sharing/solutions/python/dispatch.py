from matching import NearestDriver
from models import Trip


class Dispatch:
    """Matches riders to drivers and moves each trip through its states."""

    def __init__(self, fleet, tariff):
        self.fleet = fleet
        self.tariff = tariff
        self.matcher = NearestDriver()
        self.trips = {}
        self.open_by_rider = {}

    def request(self, rider, x, y):
        if not rider or rider in self.open_by_rider:
            return None
        driver = self.matcher.pick(self.fleet.available(), x, y)
        if driver is None:
            return None
        trip = Trip(f"T-{len(self.trips) + 1}", rider, driver)
        driver.trip = trip
        self.trips[trip.id] = trip
        self.open_by_rider[rider] = trip
        return trip

    def find(self, trip_id):
        return self.trips.get(trip_id)

    def arrive(self, trip_id, at):
        trip = self.trips.get(trip_id)
        return trip is not None and trip.arrive(at)

    def pick_up(self, trip_id, at):
        trip = self.trips.get(trip_id)
        return trip is not None and trip.pick_up(at)

    def drop_off(self, trip_id, at):
        trip = self.trips.get(trip_id)
        if trip is None or not trip.drop_off(at):
            return False
        trip.fare = self.tariff.price(trip)
        self.close(trip)
        return True

    def cancel(self, trip_id):
        trip = self.trips.get(trip_id)
        if trip is None or not trip.cancel():
            return False
        self.close(trip)
        return True

    def close(self, trip):
        trip.driver.trip = None
        del self.open_by_rider[trip.rider]
