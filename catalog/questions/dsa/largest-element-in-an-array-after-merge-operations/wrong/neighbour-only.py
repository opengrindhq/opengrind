def max_array_value(nums: list[int]) -> int:
    # Wrong on purpose: compares with the neighbour, not with the group's total.
    best = 0
    total = nums[-1]
    for i in range(len(nums) - 2, -1, -1):
        if nums[i] <= nums[i + 1]:
            total += nums[i]
        else:
            best = max(best, total)
            total = nums[i]
    return max(best, total)
