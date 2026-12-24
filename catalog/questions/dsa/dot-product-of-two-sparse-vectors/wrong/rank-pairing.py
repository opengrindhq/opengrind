class SparseVector:
    def __init__(self, nums: list[int]):
        # Wrong on purpose: keeps only the values, so the k-th nonzero of one vector meets the k-th nonzero of the other.
        self.values = [x for x in nums if x != 0]

    def dot_product(self, vec: list[int]) -> int:
        total = 0
        k = 0
        for i, other in enumerate(vec):
            if other != 0 and k < len(self.values):
                kept = self.values[k]
                product = kept * other
                total += product
                k += 1
        return total
