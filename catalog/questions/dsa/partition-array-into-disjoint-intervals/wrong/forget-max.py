def partition_disjoint(nums):
    # Wrong on purpose: when a value forces the cut to move, the left maximum becomes that value.
    left_max = nums[0]
    split = 0
    for i in range(1, len(nums)):
        if nums[i] < left_max:
            split = i
            left_max = nums[i]
        else:
            left_max = max(left_max, nums[i])
    return split + 1
