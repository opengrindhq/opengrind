from fees import CappedFee, FlatFee


class Plan:
    """A customer's plan: for some charges, a fixed amount or a cap in place of the usual rule."""

    def __init__(self):
        self.flats = {}
        self.caps = {}

    def flat(self, segment, charge, cents):
        key = (segment, charge)
        self.caps.pop(key, None)
        self.flats[key] = cents

    def cap(self, segment, charge, cents):
        key = (segment, charge)
        self.flats.pop(key, None)
        self.caps[key] = cents

    def adjust(self, segment, charge, base):
        """The rule this plan uses for a charge, given the rule the rate card has for it."""
        key = (segment, charge)
        if key in self.flats:
            return FlatFee(self.flats[key])
        if key in self.caps:
            return CappedFee(base, self.caps[key])
        return base
