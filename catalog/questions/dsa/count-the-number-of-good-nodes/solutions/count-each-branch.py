def count_good_nodes(edges: list[list[int]]) -> int:
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    # Walk down from the root, recording each node's parent.
    parent = [-1] * n
    todo = [0]
    while todo:
        cur = todo.pop()
        for nxt in adj[cur]:
            if nxt != parent[cur]:
                parent[nxt] = cur
                todo.append(nxt)

    good = 0
    for node in range(n):
        # Walk down each child branch and count its nodes. `below` lists every node walked for this one.
        below = []
        sizes = []
        for child in adj[node]:
            if child != parent[node]:
                branch = [child]
                for cur in branch:
                    branch += [nxt for nxt in adj[cur] if nxt != parent[cur]]
                below += branch
                sizes.append(len(branch))
        if all(size == sizes[0] for size in sizes):
            good += 1
    return good
