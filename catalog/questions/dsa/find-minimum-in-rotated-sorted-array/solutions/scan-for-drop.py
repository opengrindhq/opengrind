def find_min(nums: list[int]) -> int:
    for i in range(1, len(nums)):
        before, value = nums[i - 1], nums[i]
        # The only place the list steps down is just before its smallest value.
        if value < before:
            return value
    # No drop: the list was never moved, so it climbs from its first value.
    return nums[0]
