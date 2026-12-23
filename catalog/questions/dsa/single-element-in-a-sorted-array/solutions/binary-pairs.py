def single_non_duplicate(nums: list[int]) -> int:
    lo, hi = 0, len(nums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        even = mid if mid % 2 == 0 else mid - 1
        # Before the single value a pair starts at every even position; from it on, none does.
        value, after = nums[even], nums[even + 1]
        if value == after:
            lo = even + 2
        else:
            hi = even
    return nums[lo]
