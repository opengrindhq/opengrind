def min_start_value(nums: list[int]) -> int:
    # Wrong on purpose: the lowest running total is taken only over totals that exist after a number.
    total = 0
    lowest = None
    for value in nums:
        total += value
        lowest = total if lowest is None else min(lowest, total)
    return 1 - lowest
