from models import Rider


class Dispatch:
    """Keeps the riders, gives each waiting order at most one, and takes it back when a rider drops it."""

    def __init__(self):
        self.riders = {}
        self.free = []  # free riders, the one free longest first

    def add_rider(self, name):
        if not name or name in self.riders:
            return False
        rider = Rider(name)
        self.riders[name] = rider
        self.free.append(rider)
        return True

    def assign(self, order):
        if order.rider is not None or not order.can_take_rider():
            return None
        chosen = next((r for r in self.free if r.name not in order.dropped_by), None)
        if chosen is None:
            return None
        self.free.remove(chosen)
        chosen.order = order
        order.rider = chosen
        return chosen

    def pick_up(self, order):
        return order.rider is not None and order.move("pick_up")

    def deliver(self, order):
        if not order.move("deliver"):
            return False
        order.rider.order = None
        self.free.append(order.rider)
        return True

    def drop(self, order):
        rider = order.rider
        if rider is None or not order.can_take_rider():
            return None
        order.dropped_by.add(rider.name)
        order.rider = None
        rider.order = None
        self.free.append(rider)
        return self.assign(order)

    def free_names(self):
        return [rider.name for rider in self.free]
