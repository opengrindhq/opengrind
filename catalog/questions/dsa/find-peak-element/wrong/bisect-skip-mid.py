def find_peak_element(nums: list[int]) -> int:
    # Wrong on purpose: when the array falls at the middle, the search drops the middle as well.
    lo, hi = 0, len(nums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if nums[mid] < nums[mid + 1]:
            lo = mid + 1
        else:
            hi = mid - 1
    return lo
