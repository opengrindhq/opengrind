def check_subarray_sum(nums, k):
    n = len(nums)
    for start in range(n):
        total = 0
        for end in range(start, n):
            total += nums[end]
            if end > start and total % k == 0:
                return True
    return False
