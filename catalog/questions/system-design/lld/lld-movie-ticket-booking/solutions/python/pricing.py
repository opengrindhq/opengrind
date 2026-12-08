class PriceList:
    """The price of each kind of seat in one show, in cents."""

    def __init__(self):
        self.cents_by_kind = {}

    def set_price(self, kind, cents):
        if not kind or cents < 0:
            return False
        self.cents_by_kind[kind] = cents
        return True

    def price_of(self, seats):
        return sum(self.cents_by_kind.get(seat.kind, 0) for seat in seats)
