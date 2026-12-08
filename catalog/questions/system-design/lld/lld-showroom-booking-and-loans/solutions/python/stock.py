from models import Vehicle


class Stock:
    """The cars the showroom has, in the order they were added."""

    def __init__(self):
        self.vehicles = {}

    def add(self, vin, model, price):
        if not vin or not model or price <= 0 or vin in self.vehicles:
            return False
        self.vehicles[vin] = Vehicle(vin, model, price)
        return True

    def find(self, vin):
        return self.vehicles.get(vin)

    def available(self):
        return [v.vin for v in self.vehicles.values() if not v.held]
