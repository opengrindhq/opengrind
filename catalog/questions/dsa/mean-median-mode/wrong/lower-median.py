from math import gcd


def mean_median_mode(nums: list[int]) -> list[int]:
    # Wrong on purpose: for an even count, the median is only the lower middle value.
    n = len(nums)
    total = sum(nums)
    g = gcd(total, n)
    s = sorted(nums)
    if n % 2 == 1:
        med_p, med_q = s[n // 2], 1
    else:
        med_p, med_q = s[n // 2 - 1], 1
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    top = max(counts.values())
    mode = min(x for x in counts if counts[x] == top)
    return [total // g, n // g, med_p, med_q, mode]
