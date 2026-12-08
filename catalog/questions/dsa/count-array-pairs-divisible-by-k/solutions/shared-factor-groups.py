from collections import Counter
from math import gcd


def count_pairs(nums: list[int], k: int) -> int:
    # Only the part of each number that shares a factor with k decides whether a pair works.
    groups = list(Counter(gcd(x, k) for x in nums).items())
    total = 0
    for index, (g1, c1) in enumerate(groups):
        if (g1 * g1) % k == 0:
            total += c1 * (c1 - 1) // 2
        for g2, c2 in groups[index + 1:]:
            if (g1 * g2) % k == 0:
                total += c1 * c2
    return total
