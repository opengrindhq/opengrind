def count_subarrays(nums, min_k, max_k):
    # Wrong on purpose: adds the count for each end without clamping at zero, so a stale position can subtract.
    total = 0
    bad = -1
    last_min = -1
    last_max = -1
    for r, x in enumerate(nums):
        if x < min_k or x > max_k:
            bad = r
        if x == min_k:
            last_min = r
        if x == max_k:
            last_max = r
        total += min(last_min, last_max) - bad
    return total
