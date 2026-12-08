class MovieRentingSystem:
    def __init__(self, n: int, entries: list[list[int]]):
        self.copies = {(shop, movie): price for shop, movie, price in entries}
        self.rented = set()

    def search(self, movie: int) -> list[int]:
        options = sorted(
            (price, shop)
            for (shop, m), price in self.copies.items()
            if m == movie and (shop, m) not in self.rented
        )
        return [shop for _, shop in options[:5]]

    def rent(self, shop: int, movie: int) -> None:
        self.rented.add((shop, movie))

    def drop(self, shop: int, movie: int) -> None:
        self.rented.discard((shop, movie))

    def report(self) -> list[list[int]]:
        options = sorted(
            (price, shop, m)
            for (shop, m), price in self.copies.items()
            if (shop, m) in self.rented
        )
        return [[shop, m] for _, shop, m in options[:5]]
