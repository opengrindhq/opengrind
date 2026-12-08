class Cashier:
    # Wrong on purpose: once the nth customer has come in, every later customer gets the discount too.
    def __init__(self, n, discount, products, prices):
        self.n = n
        self.discount = discount
        self.price = dict(zip(products, prices))
        self.served = 0

    def get_bill(self, product, amount):
        self.served += 1
        bill = sum(self.price[p] * a for p, a in zip(product, amount))
        if self.served >= self.n:
            bill = bill * (100 - self.discount) / 100
        return bill
