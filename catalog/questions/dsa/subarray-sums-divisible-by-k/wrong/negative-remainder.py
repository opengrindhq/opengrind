import math
from collections import defaultdict


def subarrays_div_by_k(nums, k):
    seen = defaultdict(int)
    seen[0] = 1
    remainder = 0
    count = 0
    for x in nums:
        carried = remainder + x
        # The remainder keeps the sign of the number, as in C and Java.
        remainder = int(math.fmod(carried, k))
        found = seen[remainder]
        count += found
        seen[remainder] += 1
    return count
