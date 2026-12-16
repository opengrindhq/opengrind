def rob(nums: list[int]) -> int:
    # best[k]: the most coins from the first k shops. No shops, no coins.
    best = [0] * (len(nums) + 1)
    for k, money in enumerate(nums, start=1):
        skip = best[k - 1]
        rest = best[k - 2] if k > 1 else 0  # robbing this shop rules out the one before
        take = rest + money
        best[k] = max(take, skip)
    return best[-1]
