def max_subarray_sum_circular(nums):
    n = len(nums)
    best = nums[0]
    for start in range(n):
        total = 0
        for length in range(n):
            total += nums[(start + length) % n]
            best = max(best, total)
    return best
