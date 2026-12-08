from dataclasses import dataclass


@dataclass
class TicketType:
    kind: str
    price_cents: int
    quota: int
    sold: int = 0

    def sold_out(self):
        return self.sold >= self.quota


class Event:
    """One event: its capacity, ticket types and seats, and the registrations that hold a place."""

    def __init__(self, id, name, capacity, seats=None):
        self.id = id
        self.name = name
        self.capacity = capacity
        self.seats = seats
        self.types = {}
        self.active = []

    def seats_left(self):
        return self.capacity - len(self.active)

    def is_registered(self, attendee):
        return any(r.attendee == attendee for r in self.active)

    def add_type(self, kind, price_cents, quota):
        if not kind or price_cents < 0 or quota < 1 or kind in self.types:
            return False
        self.types[kind] = TicketType(kind, price_cents, quota)
        return True

    def admit(self, id, attendee, kind, seat):
        """Checks everything first, then changes everything. Returns None when the request is refused."""
        if not attendee or self.seats_left() < 1 or self.is_registered(attendee):
            return None
        ticket_type = None
        if kind:
            ticket_type = self.types.get(kind)
            if ticket_type is None or ticket_type.sold_out():
                return None
        place = ""
        if self.seats is not None:
            place = seat or self.seats.first_free()
            if not self.seats.is_free(place):
                return None
        elif seat:
            return None
        if self.seats is not None:
            self.seats.take(place)
        if ticket_type is not None:
            ticket_type.sold += 1
        price = 0 if ticket_type is None else ticket_type.price_cents
        made = Registration(id, attendee, self, kind, price, place)
        self.active.append(made)
        return made

    def release(self, registration):
        self.active.remove(registration)
        registration.active = False
        if registration.kind:
            self.types[registration.kind].sold -= 1
        if self.seats is not None and registration.seat:
            self.seats.release(registration.seat)

    def attendees(self):
        return [r.attendee for r in self.active]

    def free_seats(self):
        return [] if self.seats is None else self.seats.free_names()

    def revenue(self):
        return sum(r.price for r in self.active)


@dataclass(eq=False)
class Registration:
    id: str
    attendee: str
    event: Event
    kind: str
    price: int
    seat: str
    active: bool = True
