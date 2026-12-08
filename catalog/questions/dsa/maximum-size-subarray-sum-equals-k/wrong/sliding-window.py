def longest_subarray_with_sum(nums, k):
    left = 0
    total = 0
    best = 0
    for right, value in enumerate(nums):
        total += value
        while total > k and left <= right:
            total -= nums[left]
            left += 1
        if total == k:
            best = max(best, right - left + 1)
    return best
