def search_insert(nums: list[int], target: int) -> int:
    # Wrong on purpose: treats the problem as a lookup and reports a miss as -1.
    lo, hi = 0, len(nums) - 1
    while lo <= hi:
        mid = (lo + hi) // 2
        if nums[mid] == target:
            return mid
        if nums[mid] < target:
            lo = mid + 1
        else:
            hi = mid - 1
    return -1
