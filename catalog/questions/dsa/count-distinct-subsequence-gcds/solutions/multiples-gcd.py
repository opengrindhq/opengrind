from itertools import compress
from math import gcd


def count_distinct_gcds(nums: list[int]) -> int:
    top = max(nums)
    present = bytearray(top + 1)
    for x in nums:
        present[x] = 1
    count = 0
    for d in range(1, top + 1):
        # The values that are multiples of d: if their GCD is exactly d, then d is a subsequence GCD.
        multiples = compress(range(d, top + 1, d), present[d::d])
        if gcd(*multiples) == d:
            count += 1
    return count
