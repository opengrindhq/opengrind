class Cashier:
    def __init__(self, n: int, discount: int, products: list[int], prices: list[int]):
        self.n = n
        self.discount = discount
        self.price = dict(zip(products, prices))  # product ID -> price
        self.served = 0

    def get_bill(self, product: list[int], amount: list[int]) -> float:
        self.served += 1  # count this customer first, so the first one is number 1
        bill = 0
        for j in range(len(product)):
            unit = self.price[product[j]]
            cost = unit * amount[j]
            bill += cost
        remainder = self.served % self.n
        if remainder == 0:  # served is n, 2n, 3n, ...
            share = 100 - self.discount  # the percent still paid
            return bill * share / 100
        return bill
