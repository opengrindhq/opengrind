def max_product(nums: list[int]) -> int:
    # Wrong on purpose: only the largest running product is kept, so a negative value can't
    # turn a small product into the best one.
    best = cur = nums[0]
    for x in nums[1:]:
        cur = max(x, cur * x)
        best = max(best, cur)
    return best
