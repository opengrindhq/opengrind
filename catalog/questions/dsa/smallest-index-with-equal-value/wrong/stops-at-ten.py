def smallest_equal(nums: list[int]) -> int:
    for i in range(min(10, len(nums))):
        value = nums[i]
        remainder = i % 10
        if remainder == value:
            return i
    return -1
