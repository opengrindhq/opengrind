def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: compares each element with the original element before it, not the raised one.
    ops = 0
    for i in range(1, len(nums)):
        if nums[i] <= nums[i - 1]:
            ops += nums[i - 1] + 1 - nums[i]
    return ops
