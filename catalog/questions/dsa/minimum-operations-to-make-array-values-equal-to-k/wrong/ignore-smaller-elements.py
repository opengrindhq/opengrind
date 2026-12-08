def min_operations(nums, k):
    return len(set(x for x in nums if x > k))
