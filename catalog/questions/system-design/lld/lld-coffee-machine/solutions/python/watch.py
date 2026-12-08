class LowStockWatch:
    """The levels at or below which an ingredient counts as low."""

    def __init__(self):
        self.thresholds = {}

    def set(self, ingredient, level):
        if not ingredient or level < 0:
            return False
        self.thresholds[ingredient] = level
        return True

    def low(self, stock):
        return sorted(i for i, level in self.thresholds.items() if stock.level(i) <= level)
