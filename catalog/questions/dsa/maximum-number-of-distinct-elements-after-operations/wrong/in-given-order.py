def max_distinct_elements(nums, k):
    # Wrong on purpose: the numbers are handled in the order they are given, not from smallest to largest.
    last = -10 ** 18
    count = 0
    for x in nums:
        spot = max(x - k, last + 1)
        if spot <= x + k:
            count += 1
            last = spot
    return count
