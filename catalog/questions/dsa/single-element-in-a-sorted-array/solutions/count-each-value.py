def single_non_duplicate(nums: list[int]) -> int:
    for i, value in enumerate(nums):
        count = sum(1 for other in nums if other == value)
        if count == 1:
            return value
    return nums[-1]
