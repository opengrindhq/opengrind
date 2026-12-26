def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: compares each element with the value the one before it was given, not the value it ended on.
    ops = 0
    for i in range(1, len(nums)):
        if nums[i] <= nums[i - 1]:
            raised = nums[i - 1] + 1
            added = raised - nums[i]
            ops += added
    return ops
