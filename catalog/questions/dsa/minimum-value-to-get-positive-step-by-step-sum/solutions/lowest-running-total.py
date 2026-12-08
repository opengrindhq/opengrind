def min_start_value(nums: list[int]) -> int:
    total = 0
    lowest = 0
    for value in nums:
        total += value
        lowest = min(lowest, total)
    return 1 - lowest
