def missing_number(nums):
    # Wrong on purpose: looks for jumps between neighbours and never checks below the smallest value.
    nums = sorted(nums)
    for i in range(1, len(nums)):
        if nums[i] - nums[i - 1] > 1:
            return nums[i - 1] + 1
    return len(nums)
