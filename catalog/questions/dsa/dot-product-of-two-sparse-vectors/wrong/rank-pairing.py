class SparseVector:
    def __init__(self, nums):
        # Wrong on purpose: keeps only the values, so the k-th nonzero of one vector meets the k-th nonzero of the other.
        self.values = [x for x in nums if x != 0]

    def dot_product(self, vec):
        return sum(a * b for a, b in zip(self.values, [x for x in vec if x != 0]))
