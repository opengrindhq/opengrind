def missing_element(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts missing numbers from 1 instead of from the first value.
    lo, hi = 0, len(nums)
    while lo < hi:
        mid = (lo + hi) // 2
        if nums[mid] - (mid + 1) >= k:
            hi = mid
        else:
            lo = mid + 1
    return k + lo
