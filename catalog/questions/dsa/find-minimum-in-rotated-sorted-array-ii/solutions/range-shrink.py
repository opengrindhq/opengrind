def find_min(nums: list[int]) -> int:
    lo, hi = 0, len(nums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        middle, last = nums[mid], nums[hi]
        if middle < last:
            # The list never steps down from the middle to hi: nothing after the middle is smaller.
            hi = mid
        elif middle > last:
            # The drop lies between them, so the smallest value is after the middle.
            lo = mid + 1
        else:
            # A tie: the drop could be on either side, but the middle keeps a copy of the last value.
            hi -= 1
    return nums[lo]
