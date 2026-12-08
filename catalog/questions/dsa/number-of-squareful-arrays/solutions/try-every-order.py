from collections import Counter
from itertools import permutations
from math import factorial, isqrt


def num_squareful_perms(nums):
    total = 0
    for order in permutations(range(len(nums))):
        squareful = True
        for i in range(len(order) - 1):
            s = nums[order[i]] + nums[order[i + 1]]
            if isqrt(s) ** 2 != s:
                squareful = False
                break
        if squareful:
            total += 1
    for count in Counter(nums).values():
        total //= factorial(count)
    return total
