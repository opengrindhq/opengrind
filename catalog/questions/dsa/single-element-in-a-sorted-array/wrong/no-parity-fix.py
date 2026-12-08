def single_non_duplicate(nums: list[int]) -> int:
    # Wrong on purpose: searches the middle without lining the pairs up on their first position.
    lo, hi = 0, len(nums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if nums[mid] == nums[mid + 1]:
            lo = mid + 1
        else:
            hi = mid
    return nums[lo]
