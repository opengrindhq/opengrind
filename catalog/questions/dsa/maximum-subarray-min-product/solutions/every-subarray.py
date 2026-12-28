def max_sum_min_product(nums: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(nums)
    best = 0
    for start in range(n):
        smallest = nums[start]
        total = 0
        for end in range(start, n):
            smallest = min(smallest, nums[end])
            total += nums[end]
            product = smallest * total
            best = max(best, product)
    return best % MOD
