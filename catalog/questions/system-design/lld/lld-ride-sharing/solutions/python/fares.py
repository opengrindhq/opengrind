class MeteredFare:
    """A base, plus a price for each unit driven and each minute ridden."""

    def __init__(self):
        self.base_cents = 0
        self.cents_per_unit = 0
        self.cents_per_minute = 0

    def set(self, base_cents, cents_per_unit, cents_per_minute):
        self.base_cents = base_cents
        self.cents_per_unit = cents_per_unit
        self.cents_per_minute = cents_per_minute

    def cents(self, trip):
        minutes = trip.dropped_off_at - trip.picked_up_at
        return self.base_cents + trip.distance * self.cents_per_unit + minutes * self.cents_per_minute


class WaitingCharge:
    """What a rider pays for keeping the driver waiting beyond the free minutes."""

    def __init__(self):
        self.free_minutes = 0
        self.cents_per_minute = 0

    def set(self, free_minutes, cents_per_minute):
        self.free_minutes = free_minutes
        self.cents_per_minute = cents_per_minute

    def cents(self, trip):
        if trip.arrived_at < 0:
            return 0
        over = trip.picked_up_at - trip.arrived_at - self.free_minutes
        return over * self.cents_per_minute if over > 0 else 0


class Tariff:
    """Adds up the fare's parts when a trip is dropped off."""

    def __init__(self):
        self.metered = MeteredFare()
        self.waiting = WaitingCharge()
        self.components = [self.metered, self.waiting]

    def set_rates(self, base_cents, cents_per_unit, cents_per_minute):
        if min(base_cents, cents_per_unit, cents_per_minute) < 0:
            return
        self.metered.set(base_cents, cents_per_unit, cents_per_minute)

    def set_waiting(self, free_minutes, cents_per_minute):
        if min(free_minutes, cents_per_minute) < 0:
            return
        self.waiting.set(free_minutes, cents_per_minute)

    def price(self, trip):
        return sum(component.cents(trip) for component in self.components)
