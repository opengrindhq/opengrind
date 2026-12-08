def max_frequency(nums, k, num_operations):
    # Wrong on purpose: counts every element within k of a target, ignoring the operation limit.
    best = 0
    for target in range(min(nums) - k, max(nums) + k + 1):
        best = max(best, sum(1 for v in nums if abs(v - target) <= k))
    return best
