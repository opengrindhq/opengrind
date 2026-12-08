def count_odd_weight_ways(n: int, edges: list[list[int]]) -> int:
    MOD = 1000000007
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    depth = [-1] * (n + 1)
    depth[1] = 0
    queue = [1]
    for node in queue:
        for nxt in adj[node]:
            if depth[nxt] < 0:
                depth[nxt] = depth[node] + 1
                queue.append(nxt)
    return pow(2, max(depth) - 1, MOD)
