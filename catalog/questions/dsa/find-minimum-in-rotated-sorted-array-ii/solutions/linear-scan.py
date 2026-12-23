def find_min(nums: list[int]) -> int:
    smallest = nums[0]
    for i, value in enumerate(nums):
        if value < smallest:
            smallest = value
    return smallest
