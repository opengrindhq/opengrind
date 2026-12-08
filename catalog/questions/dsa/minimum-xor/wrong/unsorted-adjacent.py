def min_xor(nums: list[int]) -> int:
    # Wrong on purpose: compares neighbours in input order, without sorting.
    return min(a ^ b for a, b in zip(nums, nums[1:]))
