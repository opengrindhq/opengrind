MOD = 10**9 + 7


def count_paths(n: int, roads: list[list[int]]) -> int:
    adj: list[list[tuple[int, int]]] = [[] for _ in range(n)]
    for u, v, t in roads:
        adj[u].append((v, t))
        adj[v].append((u, t))

    best = None
    ways = 0
    visited = [False] * n

    def walk(node: int, time: int) -> None:
        nonlocal best, ways
        if node == n - 1:
            if best is None or time < best:
                best, ways = time, 1
            elif time == best:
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
