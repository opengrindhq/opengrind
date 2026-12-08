def longest_subarray(nums):
    # Wrong on purpose: a run is only recorded when a smaller number ends it.
    top = max(nums)
    best = run = 0
    for x in nums:
        if x == top:
            run += 1
        else:
            best = max(best, run)
            run = 0
    return best
