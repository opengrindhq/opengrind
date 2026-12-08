def minimum_cost(nums: list[int], cost: list[int], k: int) -> int:
    # Wrong on purpose: every piece is priced as if it were the first one, so k is never multiplied by its number.
    n = len(nums)
    prefix = [0] * (n + 1)
    total = [0] * (n + 1)
    for j in range(n):
        prefix[j + 1] = prefix[j] + nums[j]
        total[j + 1] = total[j] + cost[j]
    dp = [0] * (n + 1)
    for b in range(1, n + 1):
        dp[b] = min(dp[a] + (prefix[b] + k) * (total[b] - total[a]) for a in range(b))
    return dp[n]
