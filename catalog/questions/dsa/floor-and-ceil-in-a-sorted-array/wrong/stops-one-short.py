def floor_and_ceil(nums: list[int], x: int) -> list[int]:
    # Wrong on purpose: the ceiling is only read when a value sits after the boundary.
    lo, hi = 0, len(nums)
    while lo < hi:
        mid = (lo + hi) // 2
        if nums[mid] < x:
            lo = mid + 1
        else:
            hi = mid
    ceil = nums[lo] if lo < len(nums) - 1 else -1
    if lo < len(nums) and nums[lo] == x:
        floor = x
    elif lo > 0:
        floor = nums[lo - 1]
    else:
        floor = -1
    return [floor, ceil]
