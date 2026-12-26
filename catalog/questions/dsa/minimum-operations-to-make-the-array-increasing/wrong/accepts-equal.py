def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: an element equal to the one before it is left alone.
    ops = 0
    prev = nums[0]
    for i in range(1, len(nums)):
        if nums[i] < prev:
            raised = prev + 1
            added = raised - nums[i]
            ops += added
            prev = raised
        else:
            prev = nums[i]
    return ops
