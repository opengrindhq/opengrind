from models import Booking


class Reservations:
    """Keeps every booking by id and answers whether a room is free on some nights."""

    def __init__(self):
        self.by_id = {}

    def create(self, guest, room, start, end):
        booking_id = f"B-{len(self.by_id) + 1}"
        self.by_id[booking_id] = Booking(booking_id, guest, room, start, end)
        return self.by_id[booking_id]

    def get(self, booking_id):
        return self.by_id.get(booking_id)

    def is_free(self, room, start, end):
        return not any(b.room is room and b.blocks(start, end) for b in self.by_id.values())
