def min_cost_to_form(parts: list[str], costs: list[int], target: str) -> int:
    # Wrong on purpose: each part must start exactly where the previous one ended, so overlaps are never used.
    n = len(target)
    INF = float('inf')
    dp = [INF] * (n + 1)
    dp[0] = 0
    for i in range(1, n + 1):
        for part, cost in zip(parts, costs):
            L = len(part)
            if L <= i and target[i - L:i] == part and dp[i - L] + cost < dp[i]:
                dp[i] = dp[i - L] + cost
    return -1 if dp[n] == INF else int(dp[n])
