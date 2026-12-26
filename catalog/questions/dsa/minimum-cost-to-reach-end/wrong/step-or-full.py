def min_cost(arr: list[int], k: int) -> int:
    # Wrong on purpose: only jumps of exactly one index or exactly k indices are allowed.
    n = len(arr)
    INF = float('inf')
    dp = [INF] * n
    dp[0] = 0
    for j in range(1, n):
        for step in (1, k):
            i = j - step
            if i >= 0 and dp[i] < INF:
                dp[j] = min(dp[j], dp[i] + abs(arr[j] - arr[i]))
    return dp[n - 1]
