class Catalog:
    """The products and their shelf stock. Reserving checks every line before it takes any unit."""

    def __init__(self):
        self.products = {}

    def add(self, sku, price, stock):
        from models import Product
        if not sku or price <= 0 or stock < 0 or sku in self.products:
            return False
        self.products[sku] = Product(sku, price, stock)
        return True

    def find(self, sku):
        return self.products.get(sku)

    def restock(self, sku, qty):
        product = self.products.get(sku)
        if product is None or qty <= 0:
            return False
        product.stock += qty
        return True

    def set_price(self, sku, price):
        product = self.products.get(sku)
        if product is None or price <= 0:
            return False
        product.price = price
        return True

    def stock_of(self, sku):
        product = self.products.get(sku)
        return 0 if product is None else product.stock

    def reserve(self, lines):
        for sku, qty in lines.items():
            product = self.products.get(sku)
            if product is None or product.stock < qty:
                return False
        for sku, qty in lines.items():
            self.products[sku].stock -= qty
        return True

    def release(self, lines):
        for sku, qty in lines.items():
            self.products[sku].stock += qty
