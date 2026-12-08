def minimum_incompatibility(nums, k):
    # Wrong on purpose: sort, cut into k equal blocks, and give up if any block repeats a value.
    n = len(nums)
    m = n // k
    a = sorted(nums)
    total = 0
    for g in range(k):
        block = a[g * m:(g + 1) * m]
        if len(set(block)) < m:
            return -1
        total += block[-1] - block[0]
    return total
