def longest_subarray_with_sum(nums, k):
    best = 0
    for start in range(len(nums)):
        total = 0
        for end in range(start, len(nums)):
            total += nums[end]  # the sum of the run from start to end
            if total == k:
                length = end - start + 1
                best = max(best, length)
    return best
