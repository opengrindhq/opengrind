def zero_filled_subarray(nums: list[int]) -> int:
    return sum(1 for x in nums if x == 0)
