def minimize_squared_gaps_after_one_insertion(nums: list[int]) -> int:
    total = 0
    widest = 0
    for i in range(1, len(nums)):
        left, right = nums[i - 1], nums[i]
        gap = abs(right - left)
        square = gap * gap
        total += square
        widest = max(widest, gap)
    # Cutting a gap in the middle saves half its square, rounded down, so the widest gap saves the most.
    saving = widest * widest // 2
    return total - saving
