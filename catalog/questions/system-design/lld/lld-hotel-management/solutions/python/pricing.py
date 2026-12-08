from models import TYPES


class Rates:
    """The price of one night for each room type."""

    def __init__(self):
        self.cents_per_night = {}

    def set_rate(self, kind, cents):
        if kind in TYPES and cents >= 0:
            self.cents_per_night[kind] = cents

    def of(self, kind):
        return self.cents_per_night.get(kind, 0)
