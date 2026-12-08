def count_inversions(nums):
    # Wrong on purpose: compares only neighbouring values.
    return sum(1 for i in range(len(nums) - 1) if nums[i] > nums[i + 1])
