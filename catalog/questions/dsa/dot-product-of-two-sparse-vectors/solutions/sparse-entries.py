class SparseVector:
    def __init__(self, nums):
        # Only the nonzero entries are kept, as (position, value) pairs.
        self.entries = [(i, x) for i, x in enumerate(nums) if x != 0]

    def dot_product(self, vec):
        return sum(x * vec[i] for i, x in self.entries)
