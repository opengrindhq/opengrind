from collections import deque

MOD = 10**9 + 7


def count_restricted_paths(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: measures distance to node n in edges, ignoring the weights.
    graph = [[] for _ in range(n + 1)]
    for u, v, _ in edges:
        graph[u].append(v)
        graph[v].append(u)

    hops = [-1] * (n + 1)
    hops[n] = 0
    queue = deque([n])
    while queue:
        u = queue.popleft()
        for v in graph[u]:
            if hops[v] < 0:
                hops[v] = hops[u] + 1
                queue.append(v)

    ways = [0] * (n + 1)
    ways[n] = 1
    for u in sorted(range(1, n + 1), key=lambda x: hops[x]):
        if u == n:
            continue
        for v in graph[u]:
            if hops[v] < hops[u]:
                ways[u] += ways[v]
        ways[u] %= MOD
    return ways[1]
