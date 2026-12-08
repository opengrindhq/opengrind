class Menu:
    """The drinks on offer and their prices."""

    def __init__(self):
        self.recipes = {}
        self.prices = {}

    def add(self, recipe):
        if recipe.name in self.recipes:
            return False
        self.recipes[recipe.name] = recipe
        return True

    def find(self, name):
        return self.recipes.get(name)

    def set_price(self, name, cents):
        if name not in self.recipes or cents < 0:
            return False
        self.prices[name] = cents
        return True

    def price_of(self, name):
        return self.prices.get(name, 0)
