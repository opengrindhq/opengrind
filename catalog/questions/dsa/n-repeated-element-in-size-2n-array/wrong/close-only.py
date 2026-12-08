def repeated_n_times(nums: list[int]) -> int:
    # Wrong on purpose: only compares values that are at most two places apart.
    for i in range(len(nums)):
        for j in range(i + 1, min(i + 3, len(nums))):
            if nums[i] == nums[j]:
                return nums[i]
    return -1
