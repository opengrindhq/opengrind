class ProductOfNumbers:
    def __init__(self):
        # prefix[-1] is the product of the numbers added since the last zero.
        self.prefix: list[int] = [1]

    def add(self, num: int) -> None:
        if num == 0:
            self.prefix = [1]
        else:
            self.prefix.append(self.prefix[-1] * num)

    def get_product(self, k: int) -> int:
        # len(prefix) - 1 numbers have arrived since the last zero. A window longer than that holds the zero.
        if k >= len(self.prefix):
            return 0
        return self.prefix[-1] // self.prefix[-1 - k]
