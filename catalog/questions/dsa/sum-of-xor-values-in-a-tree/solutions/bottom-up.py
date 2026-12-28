def sum_subtree_xor(parent: list[int], value: list[int]) -> int:
    n = len(parent)
    children = [[] for _ in range(n)]
    root = 0
    for i, p in enumerate(parent):
        if p == -1:
            root = i
        else:
            children[p].append(i)
    # Breadth-first order: every parent comes before its children.
    order = [root]
    for u in order:
        order.extend(children[u])
    sub = list(value)
    # Walk backwards so each node's children are folded in before the node is folded into its parent.
    for v in reversed(order):
        if v != root:
            up = parent[v]
            sub[up] ^= sub[v]
    return sum(sub) % 1000000007
