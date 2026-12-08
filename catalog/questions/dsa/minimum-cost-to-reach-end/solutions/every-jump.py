def min_cost(arr: list[int], k: int) -> int:
    n = len(arr)
    dp = [0] * n
    for j in range(1, n):
        dp[j] = min(dp[i] + abs(arr[j] - arr[i]) for i in range(max(0, j - k), j))
    return dp[n - 1]
