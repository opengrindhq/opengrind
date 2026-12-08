def minimum_difference(nums, k):
    best = 10 ** 18
    for left in range(len(nums)):
        cur = 0
        for right in range(left, len(nums)):
            cur |= nums[right]
            if cur > k:
                # Wrong: the first OR above k is never measured, though it can be the closest.
                break
            best = min(best, abs(k - cur))
    return best
