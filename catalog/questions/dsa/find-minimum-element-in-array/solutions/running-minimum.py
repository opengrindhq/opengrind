def find_minimum(nums: list[int]) -> int:
    low = nums[0]
    for i in range(1, len(nums)):
        if nums[i] < low:
            low = nums[i]
    return low
