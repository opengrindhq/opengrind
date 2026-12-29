def count_good_nodes(edges: list[list[int]]) -> int:
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    # Walk down from the root, recording each node's parent and an order where parents come first.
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

    # Going in reverse, every child is finished before its parent adds it in.
    size = [1] * n
    for node in reversed(order):
        above = parent[node]
        if above >= 0:
            size[above] += size[node]

    good = 0
    for node in range(n):
        child_sizes = {size[c] for c in adj[node] if c != parent[node]}
        if len(child_sizes) <= 1:
            good += 1
    return good
