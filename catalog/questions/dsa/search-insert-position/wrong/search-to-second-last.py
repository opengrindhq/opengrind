def search_insert(nums: list[int], target: int) -> int:
    # Wrong on purpose: the upper end is one short, so the answer past the last value is lost.
    lo, hi = 0, len(nums) - 2
    while lo <= hi:
        mid = (lo + hi) // 2
        if nums[mid] < target:
            lo = mid + 1
        elif nums[mid] > target:
            hi = mid - 1
        else:
            return mid
    return lo
