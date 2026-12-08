def check_ways(pairs: list[list[int]]) -> int:
    # Wrong on purpose: builds the tree as the real solution does, but never checks it against the pairs.
    adj = {}
    for x, y in pairs:
        adj.setdefault(x, set()).add(y)
        adj.setdefault(y, set()).add(x)
    nodes = sorted(adj, key=lambda v: (-len(adj[v]), v))
    rank = {v: i for i, v in enumerate(nodes)}
    n = len(nodes)
    if len(adj[nodes[0]]) != n - 1:
        return 0
    twin = False
    for v in nodes[1:]:
        earlier = [u for u in adj[v] if rank[u] < rank[v]]
        if not earlier:
            return 0
        p = max(earlier, key=lambda u: rank[u])
        if len(adj[p]) == len(adj[v]):
            twin = True
    return 2 if twin else 1
