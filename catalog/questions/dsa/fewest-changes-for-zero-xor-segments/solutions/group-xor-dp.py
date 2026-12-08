from collections import Counter

INF = 10**9


def min_changes(nums, k):
    # Every window has XOR zero exactly when each group of positions k apart holds one value, and those values XOR to zero.
    V = 1024
    dp = [INF] * V
    dp[0] = 0
    for j in range(k):
        group = nums[j::k]
        size = len(group)
        cnt = Counter(group)
        # A value no position in the group holds costs size; any value it could reach is also reachable from the cheapest state.
        fresh = [min(dp) + size] * V
        for v, c in cnt.items():
            cost = size - c
            cand = [dp[x ^ v] + cost for x in range(V)]
            fresh = list(map(min, fresh, cand))
        dp = fresh
    return dp[0]
