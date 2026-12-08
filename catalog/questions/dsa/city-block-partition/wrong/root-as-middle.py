# Wrong on purpose: the start block is treated like every other block and gets a parent side it does not have.
def critical_blocks(top: str, bottom: str) -> int:
    n = len(top)
    is_open = [ch == '.' for ch in top] + [ch == '.' for ch in bottom]
    total = 2 * n
    adj = [[] for _ in range(total)]
    for v in range(total):
        if not is_open[v]:
            continue
        r, c = divmod(v, n)
        for nr, nc in ((1 - r, c), (r, c - 1), (r, c + 1)):
            if 0 <= nc < n and is_open[nr * n + nc]:
                adj[v].append(nr * n + nc)
    start = next((v for v in range(total) if is_open[v]), -1)
    if start < 0:
        return 0
    disc = [-1] * total
    low = [0] * total
    parent = [-1] * total
    cuts = [0] * total
    nxt = [0] * total
    disc[start] = 0
    timer = 1
    path = [start]
    while path:
        v = path[-1]
        if nxt[v] < len(adj[v]):
            w = adj[v][nxt[v]]
            nxt[v] += 1
            if disc[w] == -1:
                parent[w] = v
                disc[w] = low[w] = timer
                timer += 1
                path.append(w)
            elif w != parent[v]:
                low[v] = min(low[v], disc[w])
        else:
            path.pop()
            p = parent[v]
            if p != -1:
                low[p] = min(low[p], low[v])
                if low[v] >= disc[p]:
                    cuts[p] += 1
    count = 0
    for v in range(total):
        if is_open[v]:
            pieces = cuts[v] + 1
            if pieces == 3:
                count += 1
    return count
