from models import BOOKED, CANCELLED, IN, OUT, TYPES, Bill, Charge, Room
from pricing import Rates
from reservations import Reservations


class FrontDesk:
    """Applies every rule about rooms and bookings, and hands back objects or None."""

    def __init__(self, singles, doubles, suites):
        # In number order, so the first match is the lowest number.
        self.rooms = []
        self.by_number = {}
        self.reservations = Reservations()
        self.rates = Rates()
        self._add_rooms("single", 1, singles)
        self._add_rooms("double", 2, doubles)
        self._add_rooms("suite", 3, suites)

    def _add_rooms(self, kind, floor, count):
        for n in range(1, count + 1):
            room = Room(str(floor * 100 + n), kind)
            self.rooms.append(room)
            self.by_number[room.number] = room

    @staticmethod
    def _valid_stay(kind, start, end):
        return kind in TYPES and 0 <= start < end

    def book(self, guest, kind, start, end):
        if not guest or not self._valid_stay(kind, start, end):
            return None
        for room in self.rooms:
            if room.kind == kind and self.reservations.is_free(room, start, end):
                return self.reservations.create(guest, room, start, end)
        return None

    def available(self, kind, start, end):
        if not self._valid_stay(kind, start, end):
            return 0
        return sum(1 for r in self.rooms if r.kind == kind and self.reservations.is_free(r, start, end))

    def cancel(self, booking_id):
        booking = self.reservations.get(booking_id)
        if booking is None or booking.state != BOOKED:
            return False
        booking.state = CANCELLED
        return True

    def room_of(self, booking_id):
        booking = self.reservations.get(booking_id)
        return None if booking is None or booking.state == CANCELLED else booking.room

    def check_in(self, booking_id, night):
        booking = self.reservations.get(booking_id)
        if booking is None or booking.state != BOOKED or night < booking.start or night >= booking.end:
            return None
        if not booking.room.ready():
            return None
        booking.room.occupy()
        booking.state = IN
        booking.checked_in = night
        return booking.room

    def check_out(self, booking_id, night):
        booking = self.reservations.get(booking_id)
        if booking is None or booking.state != IN or night <= booking.checked_in or night > booking.end:
            return False
        booking.room.vacate()
        booking.state = OUT
        booking.checked_out = night
        booking.bill = Bill(night - booking.checked_in, self.rates.of(booking.room.kind), list(booking.charges))
        return True

    def mark_clean(self, number):
        room = self.by_number.get(number)
        return room is not None and room.clean()

    def status_of(self, number):
        room = self.by_number.get(number)
        return "" if room is None else room.status

    def free_rooms(self, kind):
        return [r.number for r in self.rooms if r.kind == kind and r.ready()]

    def set_rate(self, kind, cents):
        self.rates.set_rate(kind, cents)

    def add_charge(self, booking_id, item, cents):
        booking = self.reservations.get(booking_id)
        if booking is None or booking.state != IN or not item or cents <= 0:
            return False
        booking.charges.append(Charge(item, cents))
        return True

    def bill(self, booking_id):
        booking = self.reservations.get(booking_id)
        return -1 if booking is None or booking.bill is None else booking.bill.total()

    def bill_lines(self, booking_id):
        booking = self.reservations.get(booking_id)
        return [] if booking is None or booking.bill is None else booking.bill.lines()

    def extend(self, booking_id, end):
        booking = self.reservations.get(booking_id)
        if booking is None or booking.state not in (BOOKED, IN) or end <= booking.end:
            return False
        if not self.reservations.is_free(booking.room, booking.end, end):
            return False
        booking.end = end
        return True
