def mean_median_mode(nums: list[int]) -> list[int]:
    # Wrong on purpose: the fractions are returned as they come, never reduced.
    n = len(nums)
    total = sum(nums)
    s = sorted(nums)
    if n % 2 == 1:
        med_p, med_q = s[n // 2], 1
    else:
        med_p, med_q = s[n // 2 - 1] + s[n // 2], 2
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    top = max(counts.values())
    mode = min(x for x in counts if counts[x] == top)
    return [total, n, med_p, med_q, mode]
