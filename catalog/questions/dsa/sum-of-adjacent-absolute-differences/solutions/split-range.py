def sum_adjacent_abs_diffs(nums: list[int], lo: int, hi: int) -> int:
    if lo >= hi:
        return 0
    mid = (lo + hi) // 2
    # The crossing pair has one value in each half, so neither half can count it.
    crossing = abs(nums[mid + 1] - nums[mid])
    left = sum_adjacent_abs_diffs(nums, lo, mid)
    right = sum_adjacent_abs_diffs(nums, mid + 1, hi)
    total = left + right + crossing
    return total
