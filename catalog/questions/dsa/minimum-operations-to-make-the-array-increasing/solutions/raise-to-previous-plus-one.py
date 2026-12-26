def min_operations(nums: list[int]) -> int:
    ops = 0
    prev = nums[0]
    for i in range(1, len(nums)):
        if nums[i] <= prev:
            # raised is the lowest value that beats prev, the value the element before ended on.
            raised = prev + 1
            added = raised - nums[i]
            ops += added
            prev = raised
        else:
            prev = nums[i]
    return ops
