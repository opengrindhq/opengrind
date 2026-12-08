from show import Show
from tickets import Booking, Hold


class BoxOffice:
    """Every show, hold and booking, and the one place where seats change hands."""

    def __init__(self, hold_minutes):
        self.hold_minutes = hold_minutes
        self.shows = {}
        self.holds = {}
        self.bookings = {}

    def add_show(self, name, rows, per_row):
        if not name or name in self.shows or not 1 <= rows <= 26 or not 1 <= per_row <= 50:
            return False
        self.shows[name] = Show(name, rows, per_row)
        return True

    def seat(self, show_name, seat_name):
        show = self.shows.get(show_name)
        return None if show is None else show.seat(seat_name)

    def free_count(self, show_name, now):
        show = self.shows.get(show_name)
        return 0 if show is None else show.free_count(now)

    def hold(self, show_name, names, now):
        show = self.shows.get(show_name)
        seats = None if show is None else show.pick(names)
        if seats is None or not all(seat.is_free(now) for seat in seats):
            return None
        made = Hold(f"H-{len(self.holds) + 1}", show, seats, now + self.hold_minutes)
        for seat in seats:
            seat.hold = made
        self.holds[made.id] = made
        return made

    def active_hold(self, hold_id, now):
        hold = self.holds.get(hold_id)
        return hold if hold is not None and hold.active_at(now) else None

    def release(self, hold_id, now):
        hold = self.active_hold(hold_id, now)
        if hold is None:
            return False
        hold.done = True
        return True

    def pay(self, hold_id, now):
        hold = self.active_hold(hold_id, now)
        if hold is None:
            return None
        hold.done = True
        booking = Booking(f"B-{len(self.bookings) + 1}", hold.show, hold.seats, hold.price())
        for seat in booking.seats:
            seat.booking = booking
        self.bookings[booking.id] = booking
        return booking

    def active_booking(self, booking_id):
        booking = self.bookings.get(booking_id)
        return booking if booking is not None and not booking.cancelled else None

    def cancel(self, booking_id):
        booking = self.active_booking(booking_id)
        if booking is None:
            return False
        booking.cancelled = True
        for seat in booking.seats:
            seat.booking = None
        return True

    def set_row_kind(self, show_name, row, kind):
        show = self.shows.get(show_name)
        return show is not None and show.set_row_kind(row, kind)

    def set_price(self, show_name, kind, cents):
        show = self.shows.get(show_name)
        return show is not None and show.prices.set_price(kind, cents)

    def change_seats(self, booking_id, names, now):
        booking = self.active_booking(booking_id)
        seats = None if booking is None else booking.show.pick(names)
        if seats is None or not all(seat.booking is booking or seat.is_free(now) for seat in seats):
            return False
        for seat in booking.seats:
            seat.booking = None
        for seat in seats:
            seat.booking = booking
        booking.seats = seats
        booking.cents = booking.show.prices.price_of(seats)
        return True
