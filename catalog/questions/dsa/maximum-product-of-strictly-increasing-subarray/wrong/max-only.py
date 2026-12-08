def max_increasing_product(nums: list[int]) -> int:
    # Wrong on purpose: keeps only the largest running product, forgetting the smallest.
    best = cur = nums[0]
    for i in range(1, len(nums)):
        x = nums[i]
        if x > nums[i - 1]:
            cur = max(x, cur * x)
        else:
            cur = x
        best = max(best, cur)
    return best
