from collections import Counter


def min_changes(nums, k):
    # Every window has XOR zero exactly when each group of positions k apart holds one value, and those values XOR to zero.
    # V is the smallest power of two above every value, 1024 at most: no XOR of the values reaches it.
    V = min(1024, 1 << max(nums).bit_length())
    INF = float("inf")
    dp = [INF] * V
    dp[0] = 0
    for j in range(k):
        group = nums[j::k]
        size = len(group)
        cnt = Counter(group)
        # A value no position in the group holds costs size; any XOR it could reach is also reachable from the cheapest state.
        cheapest = min(dp)
        cost = size
        fresh = [cheapest + cost] * V
        for v, c in cnt.items():
            cost = size - c
            cand = [dp[x ^ v] + cost for x in range(V)]
            fresh = list(map(min, fresh, cand))
        dp = fresh
    return dp[0]
