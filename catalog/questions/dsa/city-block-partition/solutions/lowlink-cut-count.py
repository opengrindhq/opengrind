def critical_blocks(top: str, bottom: str) -> int:
    n = len(top)
    is_open = [ch == '.' for ch in top] + [ch == '.' for ch in bottom]
    total = 2 * n
    adj = [[] for _ in range(total)]
    for v in range(total):
        if not is_open[v]:
            continue
        r, c = divmod(v, n)
        near = ((1 - r, c), (r, c - 1), (r, c + 1))
        adj[v] = [nr * n + nc for nr, nc in near if 0 <= nc < n and is_open[nr * n + nc]]
    start = next((v for v in range(total) if is_open[v]), -1)
    if start < 0:
        return 0
    disc = [-1] * total
    low = [-1] * total
    parent = [-1] * total
    cuts = [0] * total
    nxt = [0] * total
    disc[start] = low[start] = 0
    timer = 1
    path = [start]
    while path:
        v = path[-1]
        if nxt[v] < len(adj[v]):
            w = adj[v][nxt[v]]
            nxt[v] += 1
            if disc[w] == -1:
                parent[w] = v
                disc[w] = low[w] = reach = timer  # reach: the low worked out at this step
                timer += 1
                path.append(w)
            elif w != parent[v]:
                low[v] = reach = min(low[v], disc[w])
        else:
            path.pop()
            p = parent[v]
            if p != -1:
                if low[v] >= disc[p]:
                    cuts[p] += 1
                low[p] = reach = min(low[p], low[v])
    count = 0
    for v in range(total):
        if is_open[v]:
            pieces = cuts[v] if parent[v] == -1 else cuts[v] + 1
            if pieces == 3:
                count += 1
    return count
