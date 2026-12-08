def sum_good_paths(n: int, edges: list[list[int]]) -> int:
    MOD = 10**9 + 7
    adj = [[] for _ in range(n + 1)]
    for u, v, t, w in edges:
        if t == 1:
            adj[u].append((v, w))
            adj[v].append((u, w))
    total = 0
    for s in range(1, n + 1):
        dist = [-1] * (n + 1)
        dist[s] = 0
        stack = [s]
        while stack:
            x = stack.pop()
            for y, w in adj[x]:
                if dist[y] < 0:
                    dist[y] = dist[x] + w
                    stack.append(y)
        for t in range(s + 1, n + 1):
            if dist[t] >= 0:
                total += dist[t]
    return total % MOD
