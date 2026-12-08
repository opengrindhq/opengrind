def find_redundant_connection(edges: list[list[int]]) -> list[int]:
    n = len(edges)
    for skip in range(n - 1, -1, -1):
        # Build the graph without this edge, then check that every node is still reachable from node 1.
        adjacency = [[] for _ in range(n + 1)]
        for index, (a, b) in enumerate(edges):
            if index != skip:
                adjacency[a].append(b)
                adjacency[b].append(a)
        seen = {1}
        stack = [1]
        while stack:
            node = stack.pop()
            for nxt in adjacency[node]:
                if nxt not in seen:
                    seen.add(nxt)
                    stack.append(nxt)
        if len(seen) == n:
            return edges[skip]
    return []
