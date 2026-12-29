def min_operations(nums: list[int], x: int, y: int) -> int:
    gap = x - y  # what a pick takes on top of the y every number loses

    def enough(k):
        picks = 0
        for v in nums:
            rem = v - k * y
            if rem > 0:
                picks += -(-rem // gap)  # round up: a leftover of 1 still costs a pick
                if picks > k:
                    return False
        return True

    lo, hi = 0, sum(nums)  # a pick takes at least 1, so sum(nums) operations always work
    while lo < hi:
        mid = (lo + hi) // 2
        if enough(mid):
            hi = mid  # every larger count works too; mid may still be the smallest
        else:
            lo = mid + 1  # every smaller count fails too
    return lo
