def get_sum_absolute_differences(nums: list[int]) -> list[int]:
    # Wrong on purpose: each distinct value is counted once, however many times it appears.
    distinct = sorted(set(nums))
    return [sum(abs(x - v) for v in distinct) for x in nums]
