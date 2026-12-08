def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: only a strictly smaller element is treated as out of order.
    ops = 0
    prev = nums[0]
    for i in range(1, len(nums)):
        if nums[i] < prev:
            ops += prev + 1 - nums[i]
            prev = prev + 1
        else:
            prev = nums[i]
    return ops
