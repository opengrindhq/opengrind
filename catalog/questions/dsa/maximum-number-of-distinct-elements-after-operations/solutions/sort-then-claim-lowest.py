def max_distinct_elements(nums, k):
    last = -10 ** 18  # the last value handed out; nothing yet
    count = 0
    for x in sorted(nums):
        # The lowest spot this number can take that is above the last one handed out.
        spot = max(x - k, last + 1)
        if spot <= x + k:
            count += 1
            last = spot
    return count
