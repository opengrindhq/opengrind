def check_ways(pairs: list[list[int]]) -> int:
    adj = {}
    for x, y in pairs:
        adj.setdefault(x, set()).add(y)
        adj.setdefault(y, set()).add(x)
    # Most pairs first; ties by label, so the order is fixed.
    nodes = sorted(adj, key=lambda v: (-len(adj[v]), v))
    counts = [len(adj[v]) for v in nodes]
    rank = {v: i for i, v in enumerate(nodes)}
    n = len(nodes)
    # The root is paired with every other node.
    if counts[0] != n - 1:
        return 0
    # The tree is a list of (node, parent), and anc holds every node above each node.
    tree = [(nodes[0], None)]
    anc = {nodes[0]: set()}
    twin = False
    for v in nodes[1:]:
        earlier = [u for u in adj[v] if rank[u] < rank[v]]
        if not earlier:
            return 0
        # The nearest earlier partner is the deepest ancestor, which is the parent.
        p = max(earlier, key=lambda u: rank[u])
        tree.append((v, p))
        above = anc[p] | {p}
        anc[v] = above
        parent_pairs, own_pairs = counts[rank[p]], counts[rank[v]]
        # A parent with as many pairs as its child has only that child, so the two can swap places.
        if parent_pairs == own_pairs:
            twin = True
    # Every pair must be an ancestor link, and the tree must have no other links.
    for x, y in pairs:
        if x not in anc[y] and y not in anc[x]:
            return 0
    links = sum(len(anc[v]) for v in nodes)
    if links != len(pairs):
        return 0
    return 2 if twin else 1
