def max_ascending_sum(nums: list[int]) -> int:
    # Wrong on purpose: a new stretch starts with a total of zero, without the value that broke the old one.
    best = current = nums[0]
    for i in range(1, len(nums)):
        before = nums[i - 1]
        value = nums[i]
        if value > before:
            current += value
        else:
            current = 0
        best = max(best, current)
    return best
