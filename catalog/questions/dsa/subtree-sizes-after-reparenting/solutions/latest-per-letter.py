def find_subtree_sizes(parent: list[int], s: str) -> list[int]:
    n = len(parent)
    children = [[] for _ in range(n)]
    for i in range(1, n):
        children[parent[i]].append(i)

    # latest[c] is the deepest node on the current path whose letter is c, or -1.
    latest = [-1] * 26
    saved = [-1] * n
    new_parent = [-1] * n
    order = []
    stack = [0]
    while stack:
        v = stack.pop()
        if v < 0:
            node = ~v
            c = ord(s[node]) - 97
            nearest = saved[node]
            latest[c] = nearest  # put back what this node replaced
            continue
        c = ord(s[v]) - 97
        nearest = latest[c]
        new_parent[v] = nearest if nearest != -1 else parent[v]
        order.append(v)
        saved[v] = nearest
        latest[c] = v
        stack.append(~v)
        stack.extend(children[v])

    # A node's new parent was above it in the walk, so going backwards finishes every child before its parent.
    size = [1] * n
    for u in reversed(order):
        above = new_parent[u]
        if above != -1:
            size[above] += size[u]
    return size
