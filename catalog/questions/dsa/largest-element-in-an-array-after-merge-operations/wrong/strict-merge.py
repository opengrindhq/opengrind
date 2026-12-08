def max_array_value(nums: list[int]) -> int:
    # Wrong on purpose: a tie is treated as a block boundary.
    best = 0
    total = nums[-1]
    for i in range(len(nums) - 2, -1, -1):
        if nums[i] < total:
            total += nums[i]
        else:
            best = max(best, total)
            total = nums[i]
    return max(best, total)
