from slot import Slot


class Schedule:
    """Owns the slots and knows where each order is placed or waiting."""

    def __init__(self):
        self.slots = {}
        self.placed = {}
        self.waiting_at = {}

    def add_slot(self, slot_id, capacity):
        if not slot_id or capacity < 0 or slot_id in self.slots:
            return False
        self.slots[slot_id] = Slot(slot_id, capacity)
        return True

    def book(self, order, slot_id):
        slot = self.slots.get(slot_id)
        if not order or slot is None or self._busy(order):
            return False
        if not slot.take(order):
            return False
        self.placed[order] = slot
        return True

    def cancel(self, order):
        slot = self.placed.pop(order, None)
        if slot is not None:
            slot.release(order)
            self._promote(slot)
            return True
        waiting = self.waiting_at.pop(order, None)
        if waiting is not None:
            waiting.waitlist.remove(order)
            return True
        return False

    def move(self, order, slot_id):
        origin = self.placed.get(order)
        target = self.slots.get(slot_id)
        if origin is None or target is None or origin is target:
            return False
        if not target.take(order):
            return False
        origin.release(order)
        self.placed[order] = target
        self._promote(origin)
        return True

    def join_waitlist(self, order, slot_id):
        slot = self.slots.get(slot_id)
        if not order or slot is None or self._busy(order) or slot.remaining() > 0:
            return False
        slot.waitlist.add(order)
        self.waiting_at[order] = slot
        return True

    def set_capacity(self, slot_id, capacity):
        slot = self.slots.get(slot_id)
        if slot is None or capacity < 0:
            return False
        slot.capacity = capacity
        self._promote(slot)
        return True

    def remaining(self, slot_id):
        slot = self.slots.get(slot_id)
        return 0 if slot is None else slot.remaining()

    def slot_of(self, order):
        return self.placed.get(order)

    def booked_orders(self, slot_id):
        slot = self.slots.get(slot_id)
        return [] if slot is None else slot.orders_copy()

    def waiting(self, slot_id):
        slot = self.slots.get(slot_id)
        return [] if slot is None else slot.waitlist.names()

    def _busy(self, order):
        return order in self.placed or order in self.waiting_at

    def _promote(self, slot):
        while slot.remaining() > 0:
            nxt = slot.waitlist.poll()
            if nxt is None:
                break
            slot.take(nxt)
            self.waiting_at.pop(nxt, None)
            self.placed[nxt] = slot
