def min_operations(nums, k):
    # Wrong on purpose: assumes one flip always settles the whole difference.
    x = 0
    for v in nums:
        x ^= v
    return 0 if x == k else 1
