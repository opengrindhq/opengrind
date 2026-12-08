from desk import Desk


class Showroom:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.desk = Desk()

    def add_vehicle(self, vin, model, price_cents):
        return self.desk.add_vehicle(vin, model, price_cents)

    def book(self, vin, customer, at):
        booking = self.desk.book(vin, customer, at)
        return "" if booking is None else booking.id

    def cancel(self, booking):
        return self.desk.cancel(booking)

    def booking_state(self, booking):
        found = self.desk.booking(booking)
        return "" if found is None else found.state()

    def is_available(self, vin):
        return self.desk.is_available(vin)

    def available(self):
        return self.desk.available()

    def start_loan(self, booking, kind, amount, months):
        loan = self.desk.start_loan(booking, kind, amount, months)
        return "" if loan is None else loan.id

    def verify(self, loan):
        return self.desk.verify(loan)

    def approve(self, loan):
        return self.desk.approve(loan)

    def reject(self, loan):
        return self.desk.reject(loan)

    def loan_state(self, loan):
        found = self.desk.loan(loan)
        return "" if found is None else found.state()

    def confirm(self, booking):
        return self.desk.confirm(booking)

    def set_hold_minutes(self, minutes):
        self.desk.set_hold_minutes(minutes)

    def expire(self, now):
        return self.desk.expire(now)
