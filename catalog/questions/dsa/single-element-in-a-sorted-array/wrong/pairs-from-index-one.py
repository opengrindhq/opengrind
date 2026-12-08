def single_non_duplicate(nums: list[int]) -> int:
    # Wrong on purpose: walks the pairs starting at index 1 instead of index 0.
    for i in range(1, len(nums) - 1, 2):
        if nums[i] != nums[i + 1]:
            return nums[i]
    return nums[0]
