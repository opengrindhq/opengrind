from models import Event
from seats import SeatMap


class Registry:
    """Owns the events and every registration, and makes the ids."""

    def __init__(self):
        self.events = {}
        self.registrations = {}

    def event(self, event_id):
        return self.events.get(event_id)

    def registration(self, registration_id):
        found = self.registrations.get(registration_id)
        return found if found is not None and found.active else None

    def create_event(self, name, capacity):
        if not name or capacity < 1:
            return None
        return self._add(Event(self._next_event_id(), name, capacity))

    def create_seated(self, name, rows, per_row):
        if not name or rows < 1 or rows > 26 or per_row < 1 or per_row > 100:
            return None
        return self._add(Event(self._next_event_id(), name, rows * per_row, SeatMap(rows, per_row)))

    def add_ticket_type(self, event_id, kind, price_cents, quota):
        found = self.events.get(event_id)
        return found is not None and found.add_type(kind, price_cents, quota)

    def sign_up(self, event_id, attendee):
        return self.admit(event_id, attendee, "", "")

    def sign_up_as(self, event_id, attendee, kind):
        if not kind:
            return None
        return self.admit(event_id, attendee, kind, "")

    def book_seat(self, event_id, attendee, seat):
        if not seat:
            return None
        return self.admit(event_id, attendee, "", seat)

    def admit(self, event_id, attendee, kind, seat):
        found = self.events.get(event_id)
        if found is None:
            return None
        made = found.admit("R-" + str(len(self.registrations) + 1), attendee, kind, seat)
        if made is not None:
            self.registrations[made.id] = made
        return made

    def cancel(self, registration_id):
        found = self.registration(registration_id)
        if found is None:
            return False
        found.event.release(found)
        return True

    def _next_event_id(self):
        return "E-" + str(len(self.events) + 1)

    def _add(self, event):
        self.events[event.id] = event
        return event
