def single_non_duplicate(nums: list[int]) -> int:
    # Walk the pairs from the left; the first pair that doesn't match holds the single value.
    for i in range(0, len(nums) - 1, 2):
        if nums[i] != nums[i + 1]:
            return nums[i]
    return nums[-1]
