import random


class Solution:
    def __init__(self, nums):
        self.original = list(nums)

    def reset(self):
        return list(self.original)

    def shuffle(self):
        arr = list(self.original)
        if len(arr) > 1:
            i, j = random.sample(range(len(arr)), 2)
            arr[i], arr[j] = arr[j], arr[i]
        return arr
