MOD = 10**9 + 7


def count_paths(n: int, roads: list[list[int]]) -> int:
    INF = float("inf")
    adj: list[list[tuple[int, int]]] = [[] for _ in range(n)]
    for u, v, t in roads:
        adj[u].append((v, t))
        adj[v].append((u, t))

    best = INF
    ways = 0
    visited = [False] * n

    def walk(node: int, time: int) -> None:
        nonlocal best, ways
        if node == n - 1:
            total = time  # the minutes this whole route takes
            if total < best:
                best, ways = total, 1
            elif total == best:
                ways += 1
            return
        for nxt, t in adj[node]:
            if not visited[nxt]:
                visited[nxt] = True
                walk(nxt, time + t)
                visited[nxt] = False

    visited[0] = True
    walk(0, 0)
    return ways % MOD
