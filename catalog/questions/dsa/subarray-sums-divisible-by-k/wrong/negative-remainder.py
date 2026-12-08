import math
from collections import defaultdict


def subarrays_div_by_k(nums, k):
    counts = defaultdict(int)
    counts[0] = 1
    remainder = 0
    total = 0
    for x in nums:
        # The remainder keeps the sign of the number, as in C and Java.
        remainder = int(math.fmod(remainder + x, k))
        total += counts[remainder]
        counts[remainder] += 1
    return total
