def check_subarray_sum(nums, k):
    n = len(nums)
    for start in range(n):
        total = 0
        for end in range(start, n):
            total += nums[end]  # the sum of the run from start to end
            remainder = total % k
            if end > start and remainder == 0:
                return True
    return False
