def find_subtree_sizes(parent: list[int], s: str) -> list[int]:
    # Wrong on purpose: the new parents are found, but the sizes are added up along the original tree.
    n = len(parent)
    children = [[] for _ in range(n)]
    for i in range(1, n):
        children[parent[i]].append(i)

    latest = [-1] * 26
    saved = [-1] * n
    new_parent = [-1] * n
    order = []
    stack = [0]
    while stack:
        v = stack.pop()
        if v < 0:
            node = ~v
            latest[ord(s[node]) - 97] = saved[node]
            continue
        c = ord(s[v]) - 97
        nearest = latest[c]
        new_parent[v] = nearest if nearest != -1 else parent[v]
        order.append(v)
        saved[v] = nearest
        latest[c] = v
        stack.append(~v)
        stack.extend(children[v])

    size = [1] * n
    for u in reversed(order):
        above = parent[u]
        if above != -1:
            size[above] += size[u]
    return size
