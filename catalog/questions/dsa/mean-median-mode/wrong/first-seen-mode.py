from math import gcd


def mean_median_mode(nums: list[int]) -> list[int]:
    # Wrong on purpose: among the most frequent values, take whichever appears first in the list.
    n = len(nums)
    total = sum(nums)
    g = gcd(total, n)
    s = sorted(nums)
    if n % 2 == 1:
        med_p, med_q = s[n // 2], 1
    else:
        pair = s[n // 2 - 1] + s[n // 2]
        h = gcd(pair, 2)
        med_p, med_q = pair // h, 2 // h
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    top = max(counts.values())
    mode = next(x for x in nums if counts[x] == top)
    return [total // g, n // g, med_p, med_q, mode]
