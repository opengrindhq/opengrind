from itertools import combinations


def minimum_incompatibility(nums, k):
    n = len(nums)
    m = n // k
    INF = float("inf")
    full = (1 << n) - 1
    # Every group of m positions with no repeated value, keyed by its bitmask, with its incompatibility.
    cost = {}
    for combo in combinations(range(n), m):
        values = [nums[i] for i in combo]
        if len(set(values)) == m:
            cost[sum(1 << i for i in combo)] = max(values) - min(values)
    best = [INF] * (full + 1)
    best[0] = 0
    for used in range(full):
        if best[used] == INF:
            continue
        free = [i for i in range(n) if not used >> i & 1]
        # The lowest unused position must go into the next group, so only groups that hold it are tried.
        low, others = free[0], free[1:]
        for combo in combinations(others, m - 1):
            group = (1 << low) | sum(1 << i for i in combo)
            if group in cost:
                total = best[used] + cost[group]
                if total < best[used | group]:
                    best[used | group] = total
    return best[full] if best[full] < INF else -1
