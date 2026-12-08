def check_subarray_sum(nums, k):
    # Wrong on purpose: only looks at pairs of neighbours, never at longer runs.
    return any((nums[i] + nums[i + 1]) % k == 0 for i in range(len(nums) - 1))
