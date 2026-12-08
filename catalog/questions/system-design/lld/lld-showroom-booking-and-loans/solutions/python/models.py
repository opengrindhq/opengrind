from dataclasses import dataclass

from lifecycle import Lifecycle

BOOKING_MOVES = {
    "held": ("pending", "confirmed", "cancelled", "expired"),
    "pending": ("held", "confirmed", "cancelled", "expired"),
    "confirmed": ("cancelled",),
    "cancelled": (),
    "expired": (),
}

LOAN_MOVES = {
    "applied": ("verified", "rejected", "withdrawn"),
    "verified": ("approved", "rejected", "withdrawn"),
    "approved": ("withdrawn",),
    "rejected": (),
    "withdrawn": (),
}


@dataclass
class Vehicle:
    vin: str
    model: str
    price: int
    held: bool = False


class Booking:
    """One car held for one customer, with its own state machine."""

    def __init__(self, id, vehicle, customer, at):
        self.id = id
        self.vehicle = vehicle
        self.customer = customer
        self.at = at
        self.loan = None
        self.lifecycle = Lifecycle("held", BOOKING_MOVES)

    def state(self):
        return self.lifecycle.state

    def can_move_to(self, nxt):
        return self.lifecycle.can_move_to(nxt)

    def move_to(self, nxt):
        return self.lifecycle.move_to(nxt)


class Loan:
    """One loan application for a booking, with its own state machine."""

    def __init__(self, id, booking, kind, amount, months):
        self.id = id
        self.booking = booking
        self.kind = kind
        self.amount = amount
        self.months = months
        self.lifecycle = Lifecycle("applied", LOAN_MOVES)

    def state(self):
        return self.lifecycle.state

    def can_move_to(self, nxt):
        return self.lifecycle.can_move_to(nxt)

    def move_to(self, nxt):
        return self.lifecycle.move_to(nxt)
