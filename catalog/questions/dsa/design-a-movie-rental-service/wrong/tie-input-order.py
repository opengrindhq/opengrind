class MovieRentingSystem:
    # Wrong on purpose: ties in price keep the order the copies were given in, not the shop number.
    def __init__(self, n: int, entries: list[list[int]]):
        self.entries = [(shop, movie, price) for shop, movie, price in entries]
        self.rented: set[tuple[int, int]] = set()

    def search(self, movie: int) -> list[int]:
        options = [
            (price, shop)
            for shop, m, price in self.entries
            if m == movie and (shop, m) not in self.rented
        ]
        options.sort(key=lambda option: option[0])
        return [shop for _, shop in options[:5]]

    def rent(self, shop: int, movie: int) -> None:
        self.rented.add((shop, movie))

    def drop(self, shop: int, movie: int) -> None:
        self.rented.discard((shop, movie))

    def report(self) -> list[list[int]]:
        options = [
            (price, shop, m)
            for shop, m, price in self.entries
            if (shop, m) in self.rented
        ]
        options.sort(key=lambda option: option[0])
        return [[shop, m] for _, shop, m in options[:5]]
