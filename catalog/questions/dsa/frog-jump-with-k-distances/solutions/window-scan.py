def min_frog_cost(heights: list[int], k: int) -> int:
    n = len(heights)
    dp = [0] * n
    for i in range(1, n):
        dp[i] = min(dp[j] + abs(heights[i] - heights[j]) for j in range(max(0, i - k), i))
    return dp[n - 1]
