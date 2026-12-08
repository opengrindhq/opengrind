def euler_path(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: checks the odd count, then walks without checking that every edge was used.
    adj = [[] for _ in range(n)]
    deg = [0] * n
    for i, (u, v) in enumerate(edges):
        adj[u].append((v, i))
        adj[v].append((u, i))
        deg[u] += 1
        deg[v] += 1
    odd = [v for v in range(n) if deg[v] % 2 == 1]
    if len(odd) not in (0, 2):
        return [-1]
    start = odd[0] if odd else edges[0][0]
    used = [False] * len(edges)
    ptr = [0] * n
    pending = [start]
    walk = []
    while pending:
        v = pending[-1]
        while ptr[v] < len(adj[v]) and used[adj[v][ptr[v]][1]]:
            ptr[v] += 1
        if ptr[v] == len(adj[v]):
            walk.append(pending.pop())
        else:
            w, i = adj[v][ptr[v]]
            used[i] = True
            pending.append(w)
    return walk[::-1]
