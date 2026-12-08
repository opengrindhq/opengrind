def running_sum(nums: list[int]) -> list[int]:
    # Wrong on purpose: a negative entry resets the total instead of lowering it.
    result = []
    total = 0
    for value in nums:
        total = 0 if value < 0 else total + value
        result.append(total)
    return result
