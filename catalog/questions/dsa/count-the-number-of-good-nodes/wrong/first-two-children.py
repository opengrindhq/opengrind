def count_good_nodes(edges: list[list[int]]) -> int:
    # Wrong on purpose: only the first two child branches of each node are compared.
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    todo = [0]
    while todo:
        node = todo.pop()
        order.append(node)
        for nxt in adj[node]:
            if not seen[nxt]:
                seen[nxt] = True
                parent[nxt] = node
                todo.append(nxt)

    size = [1] * n
    for node in reversed(order):
        if parent[node] >= 0:
            size[parent[node]] += size[node]

    good = 0
    for node in range(n):
        kids = [c for c in adj[node] if c != parent[node]]
        if len(kids) < 2 or size[kids[0]] == size[kids[1]]:
            good += 1
    return good
