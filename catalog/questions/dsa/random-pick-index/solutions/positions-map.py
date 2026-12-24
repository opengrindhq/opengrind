import random
from collections import defaultdict


class Solution:
    def __init__(self, nums):
        self.positions = defaultdict(list)
        for i, value in enumerate(nums):
            self.positions[value].append(i)

    def pick(self, target):
        matches = self.positions[target]
        slot = random.randrange(len(matches))
        return matches[slot]
