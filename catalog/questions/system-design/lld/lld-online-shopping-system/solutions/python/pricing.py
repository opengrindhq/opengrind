class PercentOff:
    """Takes a percentage off a line, with the discount rounded down to whole cents."""

    def __init__(self, percent):
        self.percent = percent

    def cost(self, price, qty):
        full = price * qty
        return full - full * self.percent // 100


class BuyGetOne:
    """In every group of buy plus one units, one is free."""

    def __init__(self, buy):
        self.buy = buy

    def cost(self, price, qty):
        free = qty // (self.buy + 1)
        return price * (qty - free)


class Pricing:
    """Turns a cart into an exact total: a rule for each product, then one rule for the whole order."""

    def __init__(self):
        self.rules = {}
        self.spend_min = 0
        self.spend_off = 0

    def set_rule(self, sku, rule):
        if rule is None:
            self.rules.pop(sku, None)
        else:
            self.rules[sku] = rule

    def set_spend_off(self, min_cents, off_cents):
        self.spend_min = min_cents
        self.spend_off = off_cents

    def total(self, cart, catalog):
        subtotal = 0
        for sku, qty in cart.lines.items():
            price = catalog.find(sku).price
            rule = self.rules.get(sku)
            subtotal += price * qty if rule is None else rule.cost(price, qty)
        if self.spend_off > 0 and subtotal >= self.spend_min:
            return max(0, subtotal - self.spend_off)
        return subtotal
