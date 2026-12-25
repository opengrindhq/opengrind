def minimum_total_distance(robot: list[int], factory: list[list[int]]) -> int:
    robots = sorted(robot)
    sites = sorted(factory)
    n = len(robots)
    inf = float("inf")
    # best[i]: the least total distance to repair the first i robots with the factories seen so far.
    best = [0] + [inf] * n
    for pos, limit in sites:
        nxt = best[:]  # this factory may take nobody
        for i in range(1, n + 1):
            walks = 0
            for k in range(1, min(limit, i) + 1):
                first = i - k
                walk = abs(robots[first] - pos)
                walks += walk  # the last k of the first i robots, all walking here
                before = best[first]
                total = before + walks
                if total < nxt[i]:
                    nxt[i] = total
        best = nxt
    return best[n]
