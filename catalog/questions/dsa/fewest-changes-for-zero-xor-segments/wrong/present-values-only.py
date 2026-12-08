from collections import Counter

INF = 10**9


def min_changes(nums, k):
    # Assumes a group can only be set to a value that one of its positions already holds.
    V = 1024
    dp = [INF] * V
    dp[0] = 0
    for j in range(k):
        group = nums[j::k]
        size = len(group)
        cnt = Counter(group)
        fresh = [INF] * V
        for v, c in cnt.items():
            cost = size - c
            for x in range(V):
                if dp[x ^ v] + cost < fresh[x]:
                    fresh[x] = dp[x ^ v] + cost
        dp = fresh
    return dp[0] if dp[0] < INF else -1
