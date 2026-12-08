def sum_adjacent_abs_diffs(nums: list[int], lo: int, hi: int) -> int:
    # Wrong on purpose: the two halves are solved, but the pair that crosses the cut is never added.
    if lo >= hi:
        return 0
    mid = (lo + hi) // 2
    return sum_adjacent_abs_diffs(nums, lo, mid) + sum_adjacent_abs_diffs(nums, mid + 1, hi)
