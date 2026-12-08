def max_subsequence(nums, k):
    order = sorted(range(len(nums)), key=lambda i: nums[i], reverse=True)
    return sorted(nums[i] for i in order[:k])
