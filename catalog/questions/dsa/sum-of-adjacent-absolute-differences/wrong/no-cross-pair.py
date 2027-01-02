def sum_adjacent_abs_diffs(nums: list[int], lo: int, hi: int) -> int:
    # Wrong on purpose: the two halves are solved, but the crossing pair is never added.
    if lo >= hi:
        return 0
    mid = (lo + hi) // 2
    left = sum_adjacent_abs_diffs(nums, lo, mid)
    right = sum_adjacent_abs_diffs(nums, mid + 1, hi)
    total = left + right
    return total
