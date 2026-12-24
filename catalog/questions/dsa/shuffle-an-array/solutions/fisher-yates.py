import random


class Solution:
    def __init__(self, nums):
        self.original = list(nums)
        self.current = list(nums)

    def reset(self):
        self.current = list(self.original)
        return list(self.current)

    def shuffle(self):
        arr = self.current
        for i in range(len(arr) - 1, 0, -1):
            free = i + 1  # positions 0 to i hold the values not placed yet
            j = random.randrange(free)
            arr[i], arr[j] = arr[j], arr[i]
        return list(arr)
