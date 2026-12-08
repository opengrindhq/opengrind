"""The ways one charge can be worked out. Each has amount(value, sofar); the rate card never asks which kind it has."""

MILLION = 1_000_000


class FlatFee:
    """The same number of cents on every trade."""

    def __init__(self, cents):
        self.cents = cents

    def amount(self, value, sofar):
        return self.cents


class PercentFee:
    """A share of the trade's value, in parts per million, rounded to the nearest cent."""

    def __init__(self, rate):
        self.rate = rate

    def amount(self, value, sofar):
        return PercentFee.share(value, self.rate)

    @staticmethod
    def share(base, rate):
        """base times rate per million, rounded to the nearest cent with halves going up."""
        return (base * rate + MILLION // 2) // MILLION


class CappedFee:
    """Another rule's amount, never more than a cap."""

    def __init__(self, inner, cap):
        self.inner = inner
        self.cap = cap

    def amount(self, value, sofar):
        return min(self.inner.amount(value, sofar), self.cap)


class TaxFee:
    """A share of other charges on the same trade, worked out after them."""

    def __init__(self, rate, on):
        self.rate = rate
        self.on = list(on)

    def amount(self, value, sofar):
        return PercentFee.share(sum(sofar.get(name) for name in self.on), self.rate)
