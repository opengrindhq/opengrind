def min_operations(nums: list[int], x: int, y: int) -> int:
    def enough(k: int) -> bool:
        picks = 0
        for v in nums:
            rem = v - k * y
            if rem > 0:
                picks += -(-rem // (x - y))
                if picks > k:
                    return False
        return True

    lo, hi = 0, sum(nums)
    while lo < hi:
        mid = (lo + hi) // 2
        if enough(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
