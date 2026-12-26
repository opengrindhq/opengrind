def missing_element(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts missing numbers from 1 instead of from the first value.
    lo, hi = 0, len(nums)
    while lo < hi:
        mid = (lo + hi) // 2
        value = nums[mid]
        missing = value - (mid + 1)
        if missing >= k:
            hi = mid
        else:
            lo = mid + 1
    answer = k + lo
    return answer
