def max_ascending_sum(nums: list[int]) -> int:
    best = current = nums[0]
    for i in range(1, len(nums)):
        before = nums[i - 1]
        value = nums[i]
        if value > before:
            current += value
        else:
            current = value
        best = max(best, current)
    return best
