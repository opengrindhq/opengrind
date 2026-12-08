def min_operations(nums, k):
    if any(x < k for x in nums):
        return -1
    return len(set(nums))
