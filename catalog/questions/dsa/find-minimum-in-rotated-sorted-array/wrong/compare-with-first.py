def find_min(nums: list[int]) -> int:
    # Wrong on purpose: compares the middle with the first value instead of the last, so a list
    # that was never moved keeps walking right.
    lo, hi = 0, len(nums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if nums[mid] >= nums[0]:
            lo = mid + 1
        else:
            hi = mid
    return nums[lo]
