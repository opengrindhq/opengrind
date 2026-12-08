from waitlist import Waitlist


class Slot:
    """One delivery slot: its capacity, its booked orders and its queue. It checks for room and takes a place in one step."""

    def __init__(self, slot_id, capacity):
        self.id = slot_id
        self.capacity = capacity
        self.orders = []
        self.waitlist = Waitlist()

    def remaining(self):
        return max(0, self.capacity - len(self.orders))

    def take(self, order):
        if self.remaining() <= 0:
            return False
        self.orders.append(order)
        return True

    def release(self, order):
        if order in self.orders:
            self.orders.remove(order)
            return True
        return False

    def orders_copy(self):
        return list(self.orders)
