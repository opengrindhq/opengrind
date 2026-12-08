def longest_subarray_with_sum(nums, k):
    best = 0
    for start in range(len(nums)):
        total = 0
        for end in range(start, len(nums)):
            total += nums[end]
            if total == k:
                best = max(best, end - start + 1)
    return best
