import random


class Solution:
    # Wrong on purpose: every later match replaces the answer on a fair coin flip.
    def __init__(self, nums):
        self.nums = nums

    def pick(self, target):
        answer = -1
        for i, value in enumerate(self.nums):
            if value == target and (answer == -1 or random.random() < 0.5):
                answer = i
        return answer
