from bisect import insort


class StockBoard:
    # Wrong on purpose: every update adds a new price and the old one never leaves.
    def __init__(self):
        self.prices = []

    def update(self, name: str, price: int) -> None:
        insort(self.prices, price)

    def query(self, k: int) -> int:
        return sum(self.prices[-k:])
