def smallest_equal(nums: list[int]) -> int:
    for i, value in enumerate(nums):
        remainder = i % 10
        if remainder == value:
            return i
    return -1
