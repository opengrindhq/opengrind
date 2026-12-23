def single_non_duplicate(nums: list[int]) -> int:
    # Walk the pairs from the left; the first two that don't match start with the single value.
    for i in range(0, len(nums) - 1, 2):
        value, after = nums[i], nums[i + 1]
        if value != after:
            return value
    return nums[-1]  # every pair matched, so the last value is alone
