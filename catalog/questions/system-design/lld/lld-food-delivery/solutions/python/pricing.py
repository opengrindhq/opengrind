from dataclasses import dataclass, field

from models import Offer
from rules import DeliveryFee, OfferDiscount, Tax


@dataclass
class Bill:
    """The lines of one bill and their running total."""

    lines: list = field(default_factory=list)
    total: int = 0

    def add(self, label, cents):
        self.lines.append(f"{label} {cents}")
        self.total += cents


class Pricing:
    """The offers and the pricing rules, run in order to build a bill."""

    def __init__(self):
        self.offers = {}
        self.tax = Tax()
        self.delivery = DeliveryFee()
        self.rules = [OfferDiscount(), self.tax, self.delivery]

    def add_offer(self, code, percent, cap_cents):
        if not code or percent < 1 or percent > 100 or cap_cents < 1 or code in self.offers:
            return False
        self.offers[code] = Offer(code, percent, cap_cents)
        return True

    def offer(self, code):
        return self.offers.get(code)

    def set_tax(self, bp):
        if bp >= 0:
            self.tax.bp = bp

    def set_delivery_fee(self, cents):
        if cents >= 0:
            self.delivery.cents = cents

    def bill(self, order):
        bill = Bill()
        bill.add("items", order.subtotal)
        for rule in self.rules:
            rule.apply(order, bill)
        return bill
