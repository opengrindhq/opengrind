def max_subsequence(nums, k):
    order = sorted(range(len(nums)), key=lambda i: nums[i], reverse=True)
    keep = sorted(order[:k])
    return [nums[i] for i in keep]
