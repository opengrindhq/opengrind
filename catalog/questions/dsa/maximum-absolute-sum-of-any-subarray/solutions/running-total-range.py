def max_absolute_sum(nums: list[int]) -> int:
    total = 0
    highest = 0
    lowest = 0
    gap = 0
    for x in nums:
        total += x
        highest = max(highest, total)
        lowest = min(lowest, total)
        gap = highest - lowest
    return gap
