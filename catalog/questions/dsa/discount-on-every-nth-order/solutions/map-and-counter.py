class Cashier:
    def __init__(self, n: int, discount: int, products: list[int], prices: list[int]):
        self.n = n
        self.discount = discount
        self.price = dict(zip(products, prices))
        self.served = 0

    def get_bill(self, product: list[int], amount: list[int]) -> float:
        self.served += 1
        bill = sum(self.price[p] * a for p, a in zip(product, amount))
        if self.served % self.n == 0:
            bill = bill * (100 - self.discount) / 100
        return bill
