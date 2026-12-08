def missing_element(nums: list[int], k: int) -> int:
    # Wrong on purpose: the search never considers the position past the last value.
    lo, hi = 0, len(nums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if nums[mid] - nums[0] - mid >= k:
            hi = mid
        else:
            lo = mid + 1
    return nums[0] + k + lo - 1
