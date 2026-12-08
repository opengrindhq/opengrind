def best_ends_minus_middle(nums: list[int]) -> int:
    # Wrong on purpose: only subarrays with at least two elements are tried.
    best = -10**18
    n = len(nums)
    for i in range(n):
        middle = 0
        for j in range(i + 1, n):
            best = max(best, nums[i] + nums[j] - middle)
            middle += nums[j]
    return best
