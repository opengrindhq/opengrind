def find_root(n: int, edges: list[list[int]]) -> int:
    links = [[] for _ in range(n)]
    for a, b in edges:
        links[a].append(b)
        links[b].append(a)
    for root in range(n):
        parent = [-1] * n
        children = [0] * n
        most = 0
        order = [root]
        for node in order:
            kids = [other for other in links[node] if other != parent[node]]
            children[node] = len(kids)
            most = max(most, children[node])
            for kid in kids:
                parent[kid] = node
                order.append(kid)
        if most <= 2:
            return root
    return -1
