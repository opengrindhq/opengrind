class ProductOfNumbers:
    def __init__(self):
        self.stream: list[int] = []

    def add(self, num: int) -> None:
        self.stream.append(num)

    def get_product(self, k: int) -> int:
        product = 1
        for num in self.stream[-k:]:
            product *= num
        return product
