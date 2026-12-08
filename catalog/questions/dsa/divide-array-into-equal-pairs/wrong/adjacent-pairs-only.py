def divide_array(nums: list[int]) -> bool:
    # Wrong on purpose: pairs are read as they stand, without grouping equal values first.
    for i in range(0, len(nums), 2):
        if nums[i] != nums[i + 1]:
            return False
    return True
