class Stock:
    """The units left of each ingredient. A recipe is taken whole or not at all."""

    def __init__(self):
        self.levels = {}

    def add(self, ingredient, amount):
        if not ingredient or amount <= 0:
            return False
        self.levels[ingredient] = self.level(ingredient) + amount
        return True

    def level(self, ingredient):
        return self.levels.get(ingredient, 0)

    def shortfall(self, recipe):
        """The ingredients of the recipe that are short, sorted by name."""
        return sorted(i for i, need in recipe.amounts.items() if self.level(i) < need)

    def take(self, recipe):
        if self.shortfall(recipe):
            return False
        for ingredient, need in recipe.amounts.items():
            self.levels[ingredient] = self.level(ingredient) - need
        return True
