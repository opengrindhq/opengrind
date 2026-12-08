def count_biconnected(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: a child counts only when it climbs strictly above its parent.
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    disc = [0] * (n + 1)
    low = [0] * (n + 1)
    parent = [0] * (n + 1)
    timer = 0
    count = 0
    for s in range(1, n + 1):
        if disc[s] or not adj[s]:
            continue
        timer += 1
        disc[s] = low[s] = timer
        stack = [(s, 0)]
        while stack:
            u, i = stack[-1]
            if i < len(adj[u]):
                stack[-1] = (u, i + 1)
                v = adj[u][i]
                if disc[v] == 0:
                    parent[v] = u
                    timer += 1
                    disc[v] = low[v] = timer
                    stack.append((v, 0))
                elif v != parent[u]:
                    low[u] = min(low[u], disc[v])
            else:
                stack.pop()
                if stack:
                    p = stack[-1][0]
                    low[p] = min(low[p], low[u])
                    if low[u] > disc[p]:
                        count += 1
    return count
