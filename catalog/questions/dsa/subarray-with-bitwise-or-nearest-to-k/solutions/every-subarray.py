def minimum_difference(nums, k):
    best = float("inf")
    n = len(nums)
    for left in range(n):
        cur = 0
        for right in range(left, n):
            cur |= nums[right]  # the OR of the part from left to right
            gap = abs(k - cur)
            best = min(best, gap)
    return best
