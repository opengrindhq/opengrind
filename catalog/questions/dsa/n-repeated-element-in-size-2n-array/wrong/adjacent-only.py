def repeated_n_times(nums: list[int]) -> int:
    # Wrong on purpose: only looks for two equal values side by side.
    for i in range(len(nums) - 1):
        if nums[i] == nums[i + 1]:
            return nums[i]
    return -1
