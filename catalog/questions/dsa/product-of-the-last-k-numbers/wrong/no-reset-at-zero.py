class ProductOfNumbers:
    # Wrong on purpose: the running products never restart at a zero.
    def __init__(self):
        self.prefix = [1]

    def add(self, num: int) -> None:
        self.prefix.append(self.prefix[-1] * num)

    def get_product(self, k: int) -> int:
        start = len(self.prefix) - 1 - k
        if start < 0:
            return 0
        newest = self.prefix[-1]
        before = self.prefix[start]
        return newest // before
