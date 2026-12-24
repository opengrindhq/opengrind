import random


class Solution:
    def __init__(self, nums):
        self.nums = nums

    def pick(self, target):
        answer = -1
        seen = 0
        for i, value in enumerate(self.nums):
            if value == target:
                seen += 1
                # The newest match takes the answer with chance one over the number of matches seen so far.
                draw = random.randint(1, seen)
                if draw == 1:
                    answer = i
        return answer
