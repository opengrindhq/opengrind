class SmallestFit:
    """Spots come in the order they should be tried, so the first free one that fits is the answer."""

    def pick(self, spots, vehicle_size):
        return next((s for s in spots if not s.taken and s.fits(vehicle_size)), None)


class ChargerFirst:
    """Tries the spots with a charger, then leaves the choice to another picker."""

    def __init__(self, otherwise):
        self.otherwise = otherwise

    def pick(self, spots, vehicle_size):
        with_charger = [s for s in spots if s.charger]
        return self.otherwise.pick(with_charger, vehicle_size) or self.otherwise.pick(spots, vehicle_size)
