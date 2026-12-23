def count_subarrays(nums, min_k, max_k):
    total = 0
    bad = -1       # last index holding a value outside the bounds
    last_min = -1  # last index holding min_k
    last_max = -1  # last index holding max_k
    for r, x in enumerate(nums):
        if x < min_k or x > max_k:
            bad = r
        if x == min_k:
            last_min = r
        if x == max_k:
            last_max = r
        # Runs ending at r start after bad, and no later than the earlier of the two bound positions.
        earliest = min(last_min, last_max)
        starts = max(0, earliest - bad)
        total += starts
    return total
