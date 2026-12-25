def get_ancestors(n: int, edges: list[list[int]]) -> list[list[int]]:
    children = [[] for _ in range(n)]
    indegree = [0] * n
    for u, v in edges:
        children[u].append(v)
        indegree[v] += 1
    # Kahn's algorithm: a node joins the order once all its parents are in it.
    order = [v for v in range(n) if indegree[v] == 0]
    for v in order:
        for c in children[v]:
            indegree[c] -= 1
            if indegree[c] == 0:
                order.append(c)
    ancestors = [set() for _ in range(n)]
    for v in order:
        for c in children[v]:
            ancestors[c] |= ancestors[v]
            ancestors[c].add(v)
    return [sorted(a) for a in ancestors]
