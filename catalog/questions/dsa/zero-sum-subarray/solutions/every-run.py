def has_zero_sum_subarray(nums: list[int]) -> bool:
    for start in range(len(nums)):
        total = 0
        for end in range(start, len(nums)):
            total += nums[end]  # the sum of the block from start to end
            if total == 0:
                return True
    return False
