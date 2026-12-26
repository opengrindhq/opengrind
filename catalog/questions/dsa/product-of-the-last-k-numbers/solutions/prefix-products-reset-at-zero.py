class ProductOfNumbers:
    def __init__(self):
        # prefix[i] is the product of the first i numbers added since the last zero.
        self.prefix: list[int] = [1]

    def add(self, num: int) -> None:
        if num == 0:
            self.prefix = [1]  # nothing can be divided out of 0, so start again
        else:
            self.prefix.append(self.prefix[-1] * num)

    def get_product(self, k: int) -> int:
        start = len(self.prefix) - 1 - k  # how many numbers since the last zero come before the window
        if start < 0:
            return 0  # the window reaches back to the zero
        newest = self.prefix[-1]
        before = self.prefix[start]  # the product of everything before the window
        return newest // before
