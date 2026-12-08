def smallest_equal(nums: list[int]) -> int:
    for i in range(1, len(nums)):
        if i % 10 == nums[i]:
            return i
    return -1
