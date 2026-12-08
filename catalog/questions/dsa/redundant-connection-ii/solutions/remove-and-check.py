def find_redundant_directed_connection(edges: list[list[int]]) -> list[int]:
    n = len(edges)

    def is_rooted_tree(rest: list[list[int]]) -> bool:
        parent_count = [0] * (n + 1)
        children = [[] for _ in range(n + 1)]
        for u, v in rest:
            parent_count[v] += 1
            if parent_count[v] > 1:
                return False
            children[u].append(v)
        roots = [node for node in range(1, n + 1) if parent_count[node] == 0]
        if len(roots) != 1:
            return False
        reached = 0
        stack = [roots[0]]
        while stack:
            node = stack.pop()
            reached += 1
            stack.extend(children[node])
        return reached == n

    for skip in range(n - 1, -1, -1):
        if is_rooted_tree(edges[:skip] + edges[skip + 1:]):
            return edges[skip]
    return []
