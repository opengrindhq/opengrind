from collections import Counter
from itertools import permutations
from math import factorial, isqrt


def num_squareful_perms(nums):
    n = len(nums)
    total = 0
    for order in permutations(range(n)):
        row = [nums[i] for i in order]
        squareful = True
        for at in range(n - 1):
            s = row[at] + row[at + 1]
            if isqrt(s) ** 2 != s:
                squareful = False
                break
        if squareful:
            total += 1
    answer = total
    for count in Counter(nums).values():
        answer //= factorial(count)
    return answer
