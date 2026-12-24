def search_insert(nums: list[int], target: int) -> int:
    lo, hi = 0, len(nums)
    while lo < hi:
        mid = (lo + hi) // 2
        value = nums[mid]
        if value < target:
            lo = mid + 1
        else:
            hi = mid
    return lo
