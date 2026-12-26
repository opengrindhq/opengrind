def smallest_equal(nums: list[int]) -> int:
    for i in range(1, len(nums)):
        value = nums[i]
        remainder = i % 10
        if remainder == value:
            return i
    return -1
