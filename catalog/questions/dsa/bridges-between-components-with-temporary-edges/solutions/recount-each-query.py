def max_bridges_on_path(n: int, edges: list[list[int]], queries: list[list[int]]) -> list[int]:
    def walk(changed: list[list[int]], start: int) -> tuple[list[int], list[int], list[int]]:
        # Depth-first walk. enter: when each node is reached. low: the earliest node its part can get back to.
        adj = [[] for _ in range(n)]
        for idx, (u, v) in enumerate(changed):
            adj[u].append((v, idx))
            adj[v].append((u, idx))
        enter = [-1] * n
        low = [0] * n
        parent = [-1] * n
        parent_edge = [-1] * n
        next_edge = [0] * n
        enter[start] = 0
        timer = 1
        dfs = [start]
        while dfs:
            v = dfs[-1]
            if next_edge[v] < len(adj[v]):
                to, idx = adj[v][next_edge[v]]
                next_edge[v] += 1
                if idx == parent_edge[v]:
                    continue
                if enter[to] == -1:
                    parent[to] = v
                    parent_edge[to] = idx
                    enter[to] = low[to] = timer
                    timer += 1
                    dfs.append(to)
                else:
                    low[v] = min(low[v], enter[to])
            else:
                dfs.pop()
                if parent[v] != -1:
                    low[parent[v]] = min(low[parent[v]], low[v])
        return parent, enter, low

    answers = []
    for A, B, C, D in queries:
        changed = edges + [[A, B]]
        parent, enter, low = walk(changed, C)
        # Follow the walk back from D to C. Any path from C to D crosses the same bridges.
        path = [D]
        kept = []
        v = D
        while v != C:
            above = parent[v]
            if low[v] > enter[above]:
                kept.append([above, v])
            path.append(above)
            v = above
        answers.append(len(kept))
    return answers
