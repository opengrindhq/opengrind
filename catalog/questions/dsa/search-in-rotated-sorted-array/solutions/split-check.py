def search(nums, target):
    lo, hi = 0, len(nums) - 1
    while lo <= hi:
        mid = (lo + hi) // 2
        first, middle, last = nums[lo], nums[mid], nums[hi]
        if middle == target:
            return mid
        if first <= middle:
            # The left side, lo to mid, is in increasing order: keep it only if the target lies inside it.
            if first <= target < middle:
                hi = mid - 1
            else:
                lo = mid + 1
        else:
            # The right side, mid to hi, is in increasing order: keep it only if the target lies inside it.
            if middle < target <= last:
                lo = mid + 1
            else:
                hi = mid - 1
    return -1
