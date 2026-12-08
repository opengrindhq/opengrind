from garage import Garage
from picking import ChargerFirst, SmallestFit
from pricing import Pricing


class ParkingLot:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self, small, medium, large):
        self.garage = Garage(small, medium, large)
        self.pricing = Pricing()
        self.smallest_fit = SmallestFit()
        self.charger_first = ChargerFirst(self.smallest_fit)

    def park(self, plate, size, at):
        return self._spot_name(self.garage.admit(plate, size, at, self.smallest_fit))

    def park_electric(self, plate, size, at):
        return self._spot_name(self.garage.admit(plate, size, at, self.charger_first))

    def leave(self, plate, at):
        return self._spot_name(self.garage.release(plate))

    def free_spots(self, size):
        return self.garage.free_count(size)

    def set_rate(self, size, cents_per_hour):
        self.pricing.set_rate(size, cents_per_hour)

    def fee(self, plate, at):
        ticket = self.garage.ticket_of(plate)
        return -1 if ticket is None else self.pricing.fee(ticket, at)

    def add_charger(self, spot):
        self.garage.add_charger(spot)

    @staticmethod
    def _spot_name(ticket):
        return "" if ticket is None else ticket.spot.name
