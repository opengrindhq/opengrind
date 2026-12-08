def partition_disjoint(nums: list[int]) -> int:
    left_max = nums[0]    # largest value in the left part
    running_max = nums[0]  # largest value seen so far, left part included
    split = 0
    for i in range(1, len(nums)):
        if nums[i] < left_max:
            # This value must join the left part. Every value up to here is now on the left,
            # so the left maximum is the largest value seen so far.
            split = i
            left_max = running_max
        else:
            running_max = max(running_max, nums[i])
    return split + 1
