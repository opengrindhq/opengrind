def sum_of_unique(nums: list[int]) -> int:
    # Wrong on purpose: adds each distinct value once, including values that repeat.
    return sum(set(nums))
