def max_array_value(nums: list[int]) -> int:
    best = 0
    for last in range(len(nums)):
        total = nums[last]
        before = last - 1
        while before >= 0 and nums[before] <= total:
            total += nums[before]
            before -= 1
        best = max(best, total)
    return best
