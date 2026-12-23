def search_range(nums: list[int], target: int) -> list[int]:
    # Wrong on purpose: the two edges are returned without checking that the target is there.
    def first_at_least(x: int) -> int:
        lo, hi = 0, len(nums)
        while lo < hi:
            mid = (lo + hi) // 2
            if nums[mid] < x:
                lo = mid + 1
            else:
                hi = mid
        return lo

    start = first_at_least(target)
    end = first_at_least(target + 1) - 1
    return [start, end]
