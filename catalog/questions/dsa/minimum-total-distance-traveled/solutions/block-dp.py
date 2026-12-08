def minimum_total_distance(robot: list[int], factory: list[list[int]]) -> int:
    robots = sorted(robot)
    sites = sorted(factory)
    n = len(robots)
    inf = float("inf")
    # best[i]: the least total distance to repair the first i robots with the factories seen so far.
    best = [0] + [inf] * n
    for pos, limit in sites:
        nxt = best[:]
        for i in range(1, n + 1):
            cost = 0
            for k in range(1, min(limit, i) + 1):
                cost += abs(robots[i - k] - pos)
                if best[i - k] + cost < nxt[i]:
                    nxt[i] = best[i - k] + cost
        best = nxt
    return best[n]
