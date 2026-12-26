def min_cost(arr: list[int], k: int) -> int:
    n = len(arr)
    dp = [0] * n
    for j in range(1, n):
        first = max(0, j - k)
        totals = [dp[i] + abs(arr[j] - arr[i]) for i in range(first, j)]
        dp[j] = min(totals)
    return dp[n - 1]
