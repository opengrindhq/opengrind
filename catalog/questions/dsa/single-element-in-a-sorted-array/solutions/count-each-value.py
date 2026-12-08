def single_non_duplicate(nums: list[int]) -> int:
    for value in nums:
        if sum(1 for other in nums if other == value) == 1:
            return value
    return nums[-1]
