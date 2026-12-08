def can_traverse_all_pairs(nums):
    # Wrong on purpose: only looks for a 1, never checks whether the values connect.
    return 1 not in nums
