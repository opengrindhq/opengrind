def search_range(nums: list[int], target: int) -> list[int]:
    # Wrong on purpose: returns whichever copy the halving search lands on.
    lo, hi = 0, len(nums) - 1
    while lo <= hi:
        mid = (lo + hi) // 2
        if nums[mid] == target:
            return [mid, mid]
        if nums[mid] < target:
            lo = mid + 1
        else:
            hi = mid - 1
    return [-1, -1]
