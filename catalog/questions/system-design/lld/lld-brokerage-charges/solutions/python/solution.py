from fees import MILLION, CappedFee, FlatFee, PercentFee, TaxFee
from plans import Plan
from rates import RateCard

MAX_VALUE = 100_000_000_000
MAX_CENTS = 1_000_000_000


class ChargeCalculator:
    """The class the tests call. It checks each request and passes it to the rate card or a plan."""

    def __init__(self):
        self.card = RateCard()
        self.plans = {}
        self.no_plan = Plan()

    def set_percent(self, segment, charge, rate, cap):
        if not _named(segment, charge) or not _is_rate(rate) or cap < -1 or cap > MAX_CENTS:
            return False
        rule = PercentFee(rate)
        self.card.put(segment, charge, rule if cap == -1 else CappedFee(rule, cap))
        return True

    def set_flat(self, segment, charge, cents):
        if not _named(segment, charge) or not _is_cents(cents):
            return False
        self.card.put(segment, charge, FlatFee(cents))
        return True

    def quote(self, segment, side, value):
        return self._price(segment, side, value, self.no_plan)

    def set_side(self, segment, charge, side):
        if side not in ("buy", "sell", "both"):
            return False
        return self.card.restrict(segment, charge, side)

    def set_tax(self, segment, charge, rate, on):
        if not _named(segment, charge) or not _is_rate(rate) or not on:
            return False
        if charge in on or len(set(on)) != len(on):
            return False
        if not self.card.comes_before(segment, on, charge):
            return False
        self.card.put(segment, charge, TaxFee(rate, on))
        return True

    def plan_flat(self, plan, segment, charge, cents):
        if not plan or not _named(segment, charge) or not _is_cents(cents):
            return False
        self.plans.setdefault(plan, Plan()).flat(segment, charge, cents)
        return True

    def plan_cap(self, plan, segment, charge, cents):
        if not plan or not _named(segment, charge) or not _is_cents(cents):
            return False
        self.plans.setdefault(plan, Plan()).cap(segment, charge, cents)
        return True

    def quote_plan(self, plan, segment, side, value):
        return self._price(segment, side, value, self.plans.get(plan, self.no_plan))

    def _price(self, segment, side, value, plan):
        if side not in ("buy", "sell") or value < 1 or value > MAX_VALUE:
            return []
        breakdown = self.card.price(segment, side, value, plan)
        return [] if breakdown is None else breakdown.text()


def _named(segment, charge):
    return segment != "" and charge != "" and charge != "total"


def _is_rate(rate):
    return 0 <= rate <= MILLION


def _is_cents(cents):
    return 0 <= cents <= MAX_CENTS
