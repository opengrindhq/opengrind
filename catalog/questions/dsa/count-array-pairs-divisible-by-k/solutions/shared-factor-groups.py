from math import gcd


def count_pairs(nums: list[int], k: int) -> int:
    # Only the part of each number that it shares with k decides whether a pair works.
    counts = {}
    for x in nums:
        shared = gcd(x, k)
        counts[shared] = counts.get(shared, 0) + 1

    groups = list(counts.items())
    total = 0
    for a in range(len(groups)):
        g1, c1 = groups[a]
        for b in range(a, len(groups)):
            g2, c2 = groups[b]
            product = g1 * g2
            pairs = 0
            if product % k == 0:
                pairs = c1 * (c1 - 1) // 2 if a == b else c1 * c2
            total += pairs
    return total
