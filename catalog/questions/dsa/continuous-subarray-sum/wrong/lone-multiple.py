def check_subarray_sum(nums, k):
    # Wrong on purpose: accepts any single value that is a multiple of k, forgetting the two-value rule.
    return any(value % k == 0 for value in nums)
