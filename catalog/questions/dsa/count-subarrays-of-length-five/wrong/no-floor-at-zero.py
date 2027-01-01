def count_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: goes below zero for a list of fewer than four elements.
    return len(nums) - 4
