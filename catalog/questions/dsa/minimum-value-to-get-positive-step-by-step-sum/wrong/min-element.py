def min_start_value(nums: list[int]) -> int:
    # Wrong on purpose: looks only at the smallest single number, never at the running totals.
    return max(1, 1 - min(nums))
