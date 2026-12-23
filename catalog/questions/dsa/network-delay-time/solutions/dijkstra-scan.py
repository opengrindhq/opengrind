def network_delay_time(times: list[list[int]], n: int, k: int) -> int:
    INF = float("inf")
    adj = [[] for _ in range(n + 1)]
    for u, v, w in times:
        adj[u].append((v, w))
    best = [INF] * (n + 1)
    best[k] = 0
    done = [False] * (n + 1)
    for _ in range(n):
        # Settle the unsettled node with the smallest known time; no later link can make it smaller.
        u = -1
        for node in range(1, n + 1):
            if not done[node] and best[node] < INF and (u == -1 or best[node] < best[u]):
                u = node
        if u == -1:
            break
        done[u] = True
        for v, w in adj[u]:
            arrival = best[u] + w
            if arrival < best[v]:
                best[v] = arrival
    worst = max(best[1:])
    return -1 if worst == INF else worst
