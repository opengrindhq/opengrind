def min_operations(nums, k):
    for x in nums:
        if x < k:
            return -1
    return len(set(x for x in nums if x > k))
