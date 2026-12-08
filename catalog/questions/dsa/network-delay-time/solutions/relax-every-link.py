def network_delay_time(times: list[list[int]], n: int, k: int) -> int:
    INF = float("inf")
    best = [INF] * (n + 1)
    best[k] = 0
    # A shortest route has at most n - 1 links, so n - 1 passes over every link are enough.
    for _ in range(n - 1):
        changed = False
        for u, v, w in times:
            if best[u] + w < best[v]:
                best[v] = best[u] + w
                changed = True
        if not changed:
            break
    worst = max(best[1:])
    return -1 if worst == INF else worst
