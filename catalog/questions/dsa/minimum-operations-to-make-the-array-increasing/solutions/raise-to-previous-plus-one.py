def min_operations(nums: list[int]) -> int:
    ops = 0
    prev = nums[0]
    for i in range(1, len(nums)):
        if nums[i] <= prev:
            # Raise this element to one more than the previous one, the cheapest way to get past it.
            ops += prev + 1 - nums[i]
            prev = prev + 1
        else:
            prev = nums[i]
    return ops
