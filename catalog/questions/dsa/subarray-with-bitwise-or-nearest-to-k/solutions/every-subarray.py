def minimum_difference(nums, k):
    best = float("inf")
    n = len(nums)
    for left in range(n):
        cur = 0
        for right in range(left, n):
            cur |= nums[right]
            best = min(best, abs(k - cur))
    return best
