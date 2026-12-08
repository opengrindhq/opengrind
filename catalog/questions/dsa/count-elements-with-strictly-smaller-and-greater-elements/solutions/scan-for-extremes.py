def count_elements(nums: list[int]) -> int:
    lowest, highest = min(nums), max(nums)
    return sum(1 for x in nums if lowest < x < highest)
