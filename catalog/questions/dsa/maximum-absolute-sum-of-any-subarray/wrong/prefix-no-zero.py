def max_absolute_sum(nums: list[int]) -> int:
    # Wrong on purpose: the starting zero is never recorded, so a run from the first number has no total before it.
    total = nums[0]
    highest = total
    lowest = total
    for x in nums[1:]:
        total += x
        highest = max(highest, total)
        lowest = min(lowest, total)
    return highest - lowest
