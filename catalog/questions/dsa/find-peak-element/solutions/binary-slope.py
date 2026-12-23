def find_peak_element(nums: list[int]) -> int:
    lo, hi = 0, len(nums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        value, after = nums[mid], nums[mid + 1]
        if value < after:
            lo = mid + 1  # a climb: a peak lies after mid
        else:
            hi = mid  # a fall: mid may be the peak, so keep it
    return lo
