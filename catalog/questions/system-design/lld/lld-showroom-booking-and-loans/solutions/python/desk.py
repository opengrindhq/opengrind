from loans import KINDS
from models import Booking, Loan
from stock import Stock


class Desk:
    """Runs every move of a booking or a loan, so the two state machines stay linked in one place."""

    def __init__(self):
        self.stock = Stock()
        self.bookings = {}
        self.loans = {}
        self.hold_minutes = 0

    def add_vehicle(self, vin, model, price):
        return self.stock.add(vin, model, price)

    def book(self, vin, customer, at):
        vehicle = self.stock.find(vin)
        if vehicle is None or vehicle.held or not customer:
            return None
        vehicle.held = True
        booking = Booking(f"B-{len(self.bookings) + 1}", vehicle, customer, at)
        self.bookings[booking.id] = booking
        return booking

    def cancel(self, booking_id):
        booking = self.bookings.get(booking_id)
        return booking is not None and self._release(booking, "cancelled")

    def confirm(self, booking_id):
        booking = self.bookings.get(booking_id)
        return booking is not None and booking.state() == "held" and booking.move_to("confirmed")

    def start_loan(self, booking_id, kind_name, amount, months):
        booking = self.bookings.get(booking_id)
        kind = KINDS.get(kind_name)
        if booking is None or kind is None or booking.state() != "held":
            return None
        if not kind.accepts(amount, months, booking.vehicle.price):
            return None
        loan = Loan(f"L-{len(self.loans) + 1}", booking, kind, amount, months)
        self.loans[loan.id] = loan
        booking.loan = loan
        booking.move_to("pending")
        return loan

    def verify(self, loan_id):
        loan = self.loans.get(loan_id)
        return loan is not None and loan.move_to("verified")

    def approve(self, loan_id):
        loan = self.loans.get(loan_id)
        if loan is None or not loan.can_move_to("approved") or not loan.booking.can_move_to("confirmed"):
            return False
        loan.move_to("approved")
        loan.booking.move_to("confirmed")
        return True

    def reject(self, loan_id):
        loan = self.loans.get(loan_id)
        if loan is None or not loan.can_move_to("rejected") or not loan.booking.can_move_to("held"):
            return False
        loan.move_to("rejected")
        loan.booking.move_to("held")
        return True

    def set_hold_minutes(self, minutes):
        if minutes >= 1:
            self.hold_minutes = minutes

    def expire(self, now):
        if self.hold_minutes < 1:
            return 0
        count = 0
        for booking in self.bookings.values():
            if now - booking.at >= self.hold_minutes and self._release(booking, "expired"):
                count += 1
        return count

    def is_available(self, vin):
        vehicle = self.stock.find(vin)
        return vehicle is not None and not vehicle.held

    def available(self):
        return self.stock.available()

    def booking(self, booking_id):
        return self.bookings.get(booking_id)

    def loan(self, loan_id):
        return self.loans.get(loan_id)

    def _release(self, booking, final_state):
        """Ends a booking, frees its car and withdraws its loan if the loan is still in play."""
        if not booking.move_to(final_state):
            return False
        booking.vehicle.held = False
        if booking.loan is not None:
            booking.loan.move_to("withdrawn")
        return True
