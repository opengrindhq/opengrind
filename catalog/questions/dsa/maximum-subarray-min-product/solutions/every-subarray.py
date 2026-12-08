def max_sum_min_product(nums: list[int]) -> int:
    MOD = 10**9 + 7
    best = 0
    for start in range(len(nums)):
        smallest = nums[start]
        total = 0
        for end in range(start, len(nums)):
            total += nums[end]
            smallest = min(smallest, nums[end])
            best = max(best, smallest * total)
    return best % MOD
