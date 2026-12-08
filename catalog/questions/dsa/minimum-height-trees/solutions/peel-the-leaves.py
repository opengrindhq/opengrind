def find_min_height_trees(n: int, edges: list[list[int]]) -> list[int]:
    if n <= 2:
        return list(range(n))
    adj = [set() for _ in range(n)]
    for a, b in edges:
        adj[a].add(b)
        adj[b].add(a)
    leaves = [v for v in range(n) if len(adj[v]) == 1]
    remaining = n
    # Each round removes every current leaf. Stop once one or two nodes are left: those are the centre.
    while remaining > 2:
        remaining -= len(leaves)
        next_leaves = []
        for leaf in leaves:
            for neighbour in adj[leaf]:
                adj[neighbour].discard(leaf)
                if len(adj[neighbour]) == 1:
                    next_leaves.append(neighbour)
        leaves = next_leaves
    return leaves
