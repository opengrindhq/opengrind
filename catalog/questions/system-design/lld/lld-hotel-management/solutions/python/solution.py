from desk import FrontDesk


class Hotel:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self, singles, doubles, suites):
        self.desk = FrontDesk(singles, doubles, suites)

    def book(self, guest, room_type, from_night, to_night):
        booking = self.desk.book(guest, room_type, from_night, to_night)
        return "" if booking is None else booking.id

    def cancel(self, booking):
        return self.desk.cancel(booking)

    def available(self, room_type, from_night, to_night):
        return self.desk.available(room_type, from_night, to_night)

    def room_of(self, booking):
        return self._number(self.desk.room_of(booking))

    def check_in(self, booking, night):
        return self._number(self.desk.check_in(booking, night))

    def check_out(self, booking, night):
        return self.desk.check_out(booking, night)

    def mark_clean(self, room):
        return self.desk.mark_clean(room)

    def room_status(self, room):
        return self.desk.status_of(room)

    def free_rooms(self, room_type):
        return self.desk.free_rooms(room_type)

    def set_rate(self, room_type, cents_per_night):
        self.desk.set_rate(room_type, cents_per_night)

    def add_charge(self, booking, item, cents):
        return self.desk.add_charge(booking, item, cents)

    def bill(self, booking):
        return self.desk.bill(booking)

    def bill_lines(self, booking):
        return self.desk.bill_lines(booking)

    def extend(self, booking, to_night):
        return self.desk.extend(booking, to_night)

    @staticmethod
    def _number(room):
        return "" if room is None else room.number
