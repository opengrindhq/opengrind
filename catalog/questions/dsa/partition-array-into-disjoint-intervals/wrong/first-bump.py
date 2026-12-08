def partition_disjoint(nums):
    # Wrong on purpose: cuts at the first value that is at least the largest value before it.
    best_before = nums[0]
    for i in range(1, len(nums)):
        if nums[i] >= best_before:
            return i
        best_before = max(best_before, nums[i])
    return len(nums)
