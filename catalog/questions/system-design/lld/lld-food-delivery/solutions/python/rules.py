"""The pricing rules. Each adds at most one line to a bill, and they run in a fixed order."""


class OfferDiscount:
    """Takes the order's offer off the items."""

    def apply(self, order, bill):
        if order.offer is not None:
            discount = order.offer.discount_on(order.subtotal)
            if discount > 0:
                bill.add("offer", -discount)


class Tax:
    """Tax in basis points on what the bill comes to so far."""

    def __init__(self):
        self.bp = 0

    def apply(self, order, bill):
        tax = bill.total * self.bp // 10000
        if tax > 0:
            bill.add("tax", tax)


class DeliveryFee:
    """A flat fee for bringing the food."""

    def __init__(self):
        self.cents = 0

    def apply(self, order, bill):
        if self.cents > 0:
            bill.add("delivery", self.cents)
