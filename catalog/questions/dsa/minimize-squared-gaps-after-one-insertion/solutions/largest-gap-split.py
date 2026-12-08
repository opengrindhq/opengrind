def minimize_squared_gaps_after_one_insertion(nums: list[int]) -> int:
    total = 0
    widest = 0
    for i in range(1, len(nums)):
        gap = nums[i] - nums[i - 1]
        total += gap * gap
        widest = max(widest, abs(gap))
    # Splitting a gap of size g in two saves floor(g * g / 2); the widest gap saves the most.
    return total - widest * widest // 2
