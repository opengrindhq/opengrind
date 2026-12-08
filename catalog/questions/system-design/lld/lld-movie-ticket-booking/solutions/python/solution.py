from box_office import BoxOffice


class Cinema:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self, hold_minutes):
        self.office = BoxOffice(hold_minutes)

    def add_show(self, show, rows, per_row):
        return self.office.add_show(show, rows, per_row)

    def hold(self, show, seats, at):
        made = self.office.hold(show, seats, at)
        return "" if made is None else made.id

    def release(self, hold, at):
        return self.office.release(hold, at)

    def seat_state(self, show, seat, at):
        found = self.office.seat(show, seat)
        return "" if found is None else found.state(at)

    def free_seats(self, show, at):
        return self.office.free_count(show, at)

    def pay(self, hold, at):
        booking = self.office.pay(hold, at)
        return "" if booking is None else booking.id

    def cancel(self, booking):
        return self.office.cancel(booking)

    def seats_of(self, booking):
        found = self.office.active_booking(booking)
        return [] if found is None else found.seat_names()

    def set_row_kind(self, show, row, kind):
        return self.office.set_row_kind(show, row, kind)

    def set_price(self, show, kind, cents):
        return self.office.set_price(show, kind, cents)

    def quote(self, hold, at):
        found = self.office.active_hold(hold, at)
        return -1 if found is None else found.price()

    def total(self, booking):
        found = self.office.active_booking(booking)
        return -1 if found is None else found.cents

    def change_seats(self, booking, seats, at):
        return self.office.change_seats(booking, seats, at)
