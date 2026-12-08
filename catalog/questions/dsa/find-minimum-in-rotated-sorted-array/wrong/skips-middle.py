def find_min(nums: list[int]) -> int:
    # Wrong on purpose: when the middle is not above the last value, it drops the middle itself,
    # so a minimum sitting at the middle is lost.
    lo, hi = 0, len(nums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if nums[mid] > nums[hi]:
            lo = mid + 1
        else:
            hi = mid - 1
    return nums[lo]
