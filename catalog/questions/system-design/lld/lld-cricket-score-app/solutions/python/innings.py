from scorecard import Scorecard


class Innings:
    """The ordered list of deliveries, and the scorecard built from them."""

    def __init__(self, rules):
        self.rules = rules
        self.card = Scorecard(rules)
        self.log = []

    def record(self, d):
        if not self.card.accepts(d):
            return False
        self.card.apply(d)
        self.log.append(d)
        return True

    def correct(self, number, d):
        if number < 1 or number > len(self.log):
            return False
        changed = list(self.log)
        changed[number - 1] = d
        return self._replay(changed)

    def undo(self):
        if not self.log:
            return False
        return self._replay(self.log[:-1])

    def entries(self):
        return [d.line(i + 1) for i, d in enumerate(self.log)]

    def _replay(self, deliveries):
        fresh = Scorecard(self.rules)
        for d in deliveries:
            if not fresh.accepts(d):
                return False
            fresh.apply(d)
        self.card = fresh
        self.log = deliveries
        return True
