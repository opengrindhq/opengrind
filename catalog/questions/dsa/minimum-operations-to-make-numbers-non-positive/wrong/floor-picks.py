def min_operations(nums: list[int], x: int, y: int) -> int:
    # Wrong on purpose: rounds the picks down, so a leftover amount below x - y costs nothing.
    def enough(k: int) -> bool:
        picks = 0
        for v in nums:
            rem = v - k * y
            if rem > 0:
                picks += rem // (x - y)
        return picks <= k

    lo, hi = 0, sum(nums)
    while lo < hi:
        mid = (lo + hi) // 2
        if enough(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
