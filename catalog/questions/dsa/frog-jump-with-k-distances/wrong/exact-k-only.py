def min_frog_cost(heights: list[int], k: int) -> int:
    # Wrong on purpose: only one-stair jumps and exactly-K jumps are considered.
    n = len(heights)
    dp = [0] * n
    for i in range(1, n):
        options = [i - 1]
        if i - k >= 0:
            options.append(i - k)
        dp[i] = min(dp[j] + abs(heights[i] - heights[j]) for j in options)
    return dp[n - 1]
