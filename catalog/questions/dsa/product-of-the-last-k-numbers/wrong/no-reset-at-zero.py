class ProductOfNumbers:
    # Wrong on purpose: the running products never restart at a zero.
    def __init__(self):
        self.prefix = [1]

    def add(self, num: int) -> None:
        self.prefix.append(self.prefix[-1] * num)

    def get_product(self, k: int) -> int:
        if k >= len(self.prefix):
            return 0
        return self.prefix[-1] // self.prefix[-1 - k]
