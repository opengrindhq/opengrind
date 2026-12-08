def missing_element(nums: list[int], k: int) -> int:
    # Find the first position whose count of missing numbers (from nums[0] upward) reaches k.
    lo, hi = 0, len(nums)
    while lo < hi:
        mid = (lo + hi) // 2
        if nums[mid] - nums[0] - mid >= k:
            hi = mid
        else:
            lo = mid + 1
    return nums[0] + k + lo - 1
