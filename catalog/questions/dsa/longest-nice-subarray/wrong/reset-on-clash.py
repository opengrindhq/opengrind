def longest_nice_subarray(nums):
    # Wrong on purpose: on a clash, the window restarts at the clashing value and drops everything before it.
    best = 0
    start = 0
    used = 0
    for i, x in enumerate(nums):
        if used & x:
            start = i
            used = 0
        used |= x
        best = max(best, i - start + 1)
    return best
