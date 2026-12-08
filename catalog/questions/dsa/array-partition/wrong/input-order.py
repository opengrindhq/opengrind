def array_pair_sum(nums: list[int]) -> int:
    # Wrong on purpose: pairs by position in the input, with no sorting.
    return sum(nums[::2])
