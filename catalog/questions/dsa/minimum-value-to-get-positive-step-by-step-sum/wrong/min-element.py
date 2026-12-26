def min_start_value(nums: list[int]) -> int:
    # Wrong on purpose: looks only at the smallest number, never at the totals.
    return max(1, 1 - min(nums))
