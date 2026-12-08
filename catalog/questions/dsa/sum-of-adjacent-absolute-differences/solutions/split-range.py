def sum_adjacent_abs_diffs(nums: list[int], lo: int, hi: int) -> int:
    if lo >= hi:
        return 0
    mid = (lo + hi) // 2
    # The pair (mid, mid + 1) is the only one that crosses the cut between the halves.
    return (sum_adjacent_abs_diffs(nums, lo, mid)
            + sum_adjacent_abs_diffs(nums, mid + 1, hi)
            + abs(nums[mid + 1] - nums[mid]))
