class SparseVector:
    def __init__(self, nums: list[int]):
        # Only the nonzero entries are kept, as (position, value) pairs.
        self.entries = []
        for i, x in enumerate(nums):
            if x != 0:
                self.entries.append((i, x))

    def dot_product(self, vec: list[int]) -> int:
        total = 0
        for i, x in self.entries:
            other = vec[i]  # the entry at the same position
            product = x * other
            total += product
        return total
