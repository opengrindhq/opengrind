class Solution:
    # Wrong on purpose: only the first index of each value is kept.
    def __init__(self, nums):
        self.first = {}
        for i, value in enumerate(nums):
            self.first.setdefault(value, i)

    def pick(self, target):
        return self.first[target]
