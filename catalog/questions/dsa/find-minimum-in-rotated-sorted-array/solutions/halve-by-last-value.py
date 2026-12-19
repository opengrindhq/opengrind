def find_min(nums: list[int]) -> int:
    lo, hi = 0, len(nums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        middle, last = nums[mid], nums[hi]
        if middle > last:
            # A drop lies between them, so the smallest value is after the middle.
            lo = mid + 1
        else:
            # The list climbs from the middle to the end of the range: nothing after the middle is smaller.
            hi = mid
    return nums[lo]
