from breakdown import Breakdown


class Charge:
    """One named charge of a segment: its rule, and the side of the trade it applies to."""

    def __init__(self, name, rule):
        self.name = name
        self.rule = rule
        self.side = "both"

    def applies_to(self, trade_side):
        return self.side == "both" or self.side == trade_side


class RateCard:
    """Every segment's charges, in the order they were first set, changed while the program runs."""

    def __init__(self):
        self.segments = {}  # segment -> {charge name -> Charge}, in the order first set

    def put(self, segment, name, rule):
        charges = self.segments.setdefault(segment, {})
        if name in charges:
            charges[name].rule = rule
        else:
            charges[name] = Charge(name, rule)

    def restrict(self, segment, name, side):
        charge = self.segments.get(segment, {}).get(name)
        if charge is None:
            return False
        charge.side = side
        return True

    def comes_before(self, segment, names, name):
        """True when every name is a charge of the segment that comes before name's place, or before the end if name is new."""
        order = list(self.segments.get(segment, {}))
        earlier = order[: order.index(name)] if name in order else order
        return all(n in earlier for n in names)

    def price(self, segment, side, value, plan):
        """The breakdown of one trade under a plan, or None for a segment with no charges."""
        charges = self.segments.get(segment)
        if charges is None:
            return None
        sofar = Breakdown()
        for charge in charges.values():
            if not charge.applies_to(side):
                continue
            rule = plan.adjust(segment, charge.name, charge.rule)
            sofar.add(charge.name, rule.amount(value, sofar))
        return sofar
