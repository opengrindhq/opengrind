from schedule import Schedule


class SlotBooking:
    """The class the tests call. It only passes calls along and turns nothing into each method's answer."""

    def __init__(self):
        self.schedule = Schedule()

    def add_slot(self, slot, capacity):
        return self.schedule.add_slot(slot, capacity)

    def book(self, order, slot):
        return self.schedule.book(order, slot)

    def cancel(self, order):
        return self.schedule.cancel(order)

    def remaining(self, slot):
        return self.schedule.remaining(slot)

    def slot_of(self, order):
        found = self.schedule.slot_of(order)
        return "" if found is None else found.id

    def booked_orders(self, slot):
        return self.schedule.booked_orders(slot)

    def move(self, order, slot):
        return self.schedule.move(order, slot)

    def join_waitlist(self, order, slot):
        return self.schedule.join_waitlist(order, slot)

    def waiting(self, slot):
        return self.schedule.waiting(slot)

    def set_capacity(self, slot, capacity):
        return self.schedule.set_capacity(slot, capacity)
