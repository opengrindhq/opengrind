class Hold:
    """A claim on some seats that ends at a set time unless it is paid for first."""

    def __init__(self, hold_id, show, seats, until):
        self.id = hold_id
        self.show = show
        self.seats = seats
        self.until = until
        self.done = False

    def active_at(self, now):
        return not self.done and now < self.until

    def price(self):
        return self.show.prices.price_of(self.seats)


class Booking:
    """A paid set of seats, with the cents it was charged."""

    def __init__(self, booking_id, show, seats, cents):
        self.id = booking_id
        self.show = show
        self.seats = list(seats)
        self.cents = cents
        self.cancelled = False

    def seat_names(self):
        return [seat.name for seat in self.seats]
