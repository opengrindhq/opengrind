class OrderDesk:
    """Joins the menu, the stock and the sales record for one brew or one sale."""

    def __init__(self, menu, stock, sales):
        self.menu = menu
        self.stock = stock
        self.sales = sales

    def brew(self, drink):
        recipe = self.menu.find(drink)
        return recipe is not None and self.stock.take(recipe)

    def order(self, drink, paid):
        recipe = self.menu.find(drink)
        if recipe is None:
            return -1
        price = self.menu.price_of(drink)
        if paid < price or not self.stock.take(recipe):
            return -1
        self.sales.record(drink, price)
        return paid - price

    def missing(self, drink):
        recipe = self.menu.find(drink)
        return [] if recipe is None else self.stock.shortfall(recipe)
