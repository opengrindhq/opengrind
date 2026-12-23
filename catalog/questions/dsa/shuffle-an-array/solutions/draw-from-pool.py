import random


class Solution:
    def __init__(self, nums):
        self.original = list(nums)

    def reset(self):
        return list(self.original)

    def shuffle(self):
        pool = list(self.original)
        result = []
        while pool:
            pick = random.randrange(len(pool))
            value = pool.pop(pick)
            result.append(value)
        return result
