class Breakdown:
    """The charges of one trade, in order, each already rounded to whole cents."""

    def __init__(self):
        self.amounts = {}

    def add(self, name, cents):
        self.amounts[name] = cents

    def get(self, name):
        return self.amounts.get(name, 0)

    def total(self):
        return sum(self.amounts.values())

    def text(self):
        return [f"{name} {cents}" for name, cents in self.amounts.items()] + [f"total {self.total()}"]
