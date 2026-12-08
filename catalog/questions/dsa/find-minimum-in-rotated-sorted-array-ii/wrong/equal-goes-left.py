def find_min(nums: list[int]) -> int:
    # Wrong on purpose: an equal middle value is treated as if the drop lies on the left.
    lo, hi = 0, len(nums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if nums[mid] <= nums[hi]:
            hi = mid
        else:
            lo = mid + 1
    return nums[lo]
