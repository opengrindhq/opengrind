from registry import Registry


class EventPlatform:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.registry = Registry()

    def create_event(self, name, capacity):
        return self._event_id(self.registry.create_event(name, capacity))

    def sign_up(self, event, attendee):
        return self._registration_id(self.registry.sign_up(event, attendee))

    def cancel(self, registration):
        return self.registry.cancel(registration)

    def seats_left(self, event):
        found = self.registry.event(event)
        return 0 if found is None else found.seats_left()

    def attendees(self, event):
        found = self.registry.event(event)
        return [] if found is None else found.attendees()

    def add_ticket_type(self, event, kind, price_cents, quota):
        return self.registry.add_ticket_type(event, kind, price_cents, quota)

    def sign_up_as(self, event, attendee, kind):
        return self._registration_id(self.registry.sign_up_as(event, attendee, kind))

    def price_of(self, registration):
        found = self.registry.registration(registration)
        return -1 if found is None else found.price

    def revenue(self, event):
        found = self.registry.event(event)
        return 0 if found is None else found.revenue()

    def create_seated_event(self, name, rows, per_row):
        return self._event_id(self.registry.create_seated(name, rows, per_row))

    def book_seat(self, event, attendee, seat):
        return self._registration_id(self.registry.book_seat(event, attendee, seat))

    def seat_of(self, registration):
        found = self.registry.registration(registration)
        return "" if found is None else found.seat

    def free_seats(self, event):
        found = self.registry.event(event)
        return [] if found is None else found.free_seats()

    @staticmethod
    def _event_id(found):
        return "" if found is None else found.id

    @staticmethod
    def _registration_id(found):
        return "" if found is None else found.id
