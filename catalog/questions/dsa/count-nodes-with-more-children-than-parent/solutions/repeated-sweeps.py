def count_nodes(n: int, edges: list[list[int]]) -> int:
    parent = [-1] * n
    reached = [False] * n
    reached[0] = True
    found = [0]
    while found:
        # One sweep over all the pairs. Stop after a sweep that finds nothing new.
        found = []
        for a, b in edges:
            if reached[a] == reached[b]:
                continue
            if reached[a]:
                up, node = a, b
            else:
                up, node = b, a
            parent[node] = up
            reached[node] = True
            found.append(node)
    children = [0] * n
    for v in range(1, n):
        children[parent[v]] += 1
    count = 0
    for v in range(1, n):
        mine = children[v]
        above = children[parent[v]]
        if mine > above:
            count += 1
    return count
