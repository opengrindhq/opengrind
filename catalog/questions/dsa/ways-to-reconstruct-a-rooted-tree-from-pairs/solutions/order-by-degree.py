def check_ways(pairs: list[list[int]]) -> int:
    adj = {}
    for x, y in pairs:
        adj.setdefault(x, set()).add(y)
        adj.setdefault(y, set()).add(x)
    # Most pairs first; ties by label, so the order is fixed.
    nodes = sorted(adj, key=lambda v: (-len(adj[v]), v))
    rank = {v: i for i, v in enumerate(nodes)}
    n = len(nodes)
    # The root is paired with every other node.
    if len(adj[nodes[0]]) != n - 1:
        return 0
    anc = {nodes[0]: set()}
    twin = False
    for v in nodes[1:]:
        earlier = [u for u in adj[v] if rank[u] < rank[v]]
        if not earlier:
            return 0
        # The nearest earlier partner is the deepest ancestor, which is the parent.
        p = max(earlier, key=lambda u: rank[u])
        anc[v] = anc[p] | {p}
        # A parent with as many pairs as its child has only that child, so the two can swap places.
        if len(adj[p]) == len(adj[v]):
            twin = True
    for x, y in pairs:
        if x not in anc[y] and y not in anc[x]:
            return 0
    if sum(len(anc[v]) for v in nodes) != len(pairs):
        return 0
    return 2 if twin else 1
