from collections import deque

MOD = 10**9 + 7


def count_paths(n: int, roads: list[list[int]]) -> int:
    # Wrong on purpose: counts the routes with the fewest roads, ignoring the minutes each road takes.
    adj: list[list[int]] = [[] for _ in range(n)]
    for u, v, _ in roads:
        adj[u].append(v)
        adj[v].append(u)

    hops = [-1] * n
    ways = [0] * n
    hops[0] = 0
    ways[0] = 1
    queue = deque([0])
    while queue:
        u = queue.popleft()
        for v in adj[u]:
            if hops[v] == -1:
                hops[v] = hops[u] + 1
                ways[v] = ways[u]
                queue.append(v)
            elif hops[v] == hops[u] + 1:
                ways[v] = (ways[v] + ways[u]) % MOD
    return ways[n - 1]
