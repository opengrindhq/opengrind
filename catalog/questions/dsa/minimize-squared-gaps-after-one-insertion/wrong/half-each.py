def minimize_squared_gaps_after_one_insertion(nums: list[int]) -> int:
    # Wrong on purpose: assumes an odd gap splits into two equal whole halves.
    total = 0
    widest = 0
    for i in range(1, len(nums)):
        gap = nums[i] - nums[i - 1]
        total += gap * gap
        widest = max(widest, abs(gap))
    half = widest // 2
    saving = widest * widest - 2 * half * half
    return total - saving
