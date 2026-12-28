from bisect import bisect_left, insort


class StockBoard:
    def __init__(self):
        self.price_of = {}  # stock -> its newest price
        self.count = {}  # price -> how many stocks hold it now
        self.prices = []  # the prices in count, lowest first

    def update(self, name: str, price: int) -> None:
        # Take the stock off its old price before it joins the new one.
        old = self.price_of.get(name)
        if old is not None:
            self.count[old] -= 1
            if self.count[old] == 0:
                del self.count[old]
                self.prices.pop(bisect_left(self.prices, old))
        self.price_of[name] = price
        if price in self.count:
            self.count[price] += 1
        else:
            self.count[price] = 1
            insort(self.prices, price)

    def query(self, k: int) -> int:
        total = 0
        left = k
        i = len(self.prices) - 1
        while i >= 0 and left > 0:
            p = self.prices[i]
            held = self.count[p]
            take = min(held, left)
            total += p * take
            left -= take
            i -= 1
        return total
