def find_redundant_directed_connection(edges: list[list[int]]) -> list[int]:
    n = len(edges)
    for skip in range(n - 1, -1, -1):
        # Build the graph without this edge.
        parent_count = [0] * (n + 1)
        children = [[] for _ in range(n + 1)]
        for index, (u, v) in enumerate(edges):
            if index != skip:
                parent_count[v] += 1
                children[u].append(v)
        # A rooted tree: nobody has two parents, one node has none, and it reaches every node.
        crowded = [node for node in range(1, n + 1) if parent_count[node] > 1]
        roots = [node for node in range(1, n + 1) if parent_count[node] == 0]
        reached = []
        if not crowded and len(roots) == 1:
            stack = [roots[0]]
            while stack:
                node = stack.pop()
                reached.append(node)
                stack.extend(children[node])
        if len(reached) == n:
            return edges[skip]
    return []
