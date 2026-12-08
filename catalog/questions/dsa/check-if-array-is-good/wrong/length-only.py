def is_good(nums):
    # Wrong on purpose: checks only the length, never the values.
    return len(nums) == max(nums) + 1
