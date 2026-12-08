def remove_duplicates(nums: list[int]) -> list[int]:
    # Wrong on purpose: compares each value with the one before it, but index -1 wraps to the last value.
    return [nums[i] for i in range(len(nums)) if nums[i] != nums[i - 1]]
