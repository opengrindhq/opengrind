from desk import OrderDesk
from menu import Menu
from recipe import Recipe
from sales import Sales
from stock import Stock
from watch import LowStockWatch


class CoffeeMachine:
    """The class the tests call. It only passes calls along and turns nothing into each method's answer."""

    def __init__(self):
        self.menu = Menu()
        self.pantry = Stock()
        self.till = Sales()
        self.watch = LowStockWatch()
        self.desk = OrderDesk(self.menu, self.pantry, self.till)

    def add_recipe(self, name, ingredients, amounts):
        recipe = Recipe.of(name, ingredients, amounts)
        return recipe is not None and self.menu.add(recipe)

    def restock(self, ingredient, amount):
        return self.pantry.add(ingredient, amount)

    def stock(self, ingredient):
        return self.pantry.level(ingredient)

    def brew(self, drink):
        return self.desk.brew(drink)

    def set_price(self, drink, cents):
        return self.menu.set_price(drink, cents)

    def order(self, drink, paid):
        return self.desk.order(drink, paid)

    def sales(self):
        return self.till.total()

    def sold(self, drink):
        return self.till.count(drink)

    def set_threshold(self, ingredient, level):
        return self.watch.set(ingredient, level)

    def low_ingredients(self):
        return self.watch.low(self.pantry)

    def missing(self, drink):
        return self.desk.missing(drink)
