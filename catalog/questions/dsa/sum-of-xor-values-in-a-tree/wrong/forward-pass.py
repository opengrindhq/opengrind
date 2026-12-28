def sum_subtree_xor(parent: list[int], value: list[int]) -> int:
    # Wrong on purpose: folds each node into its parent while walking top-down,
    # before the node's own children have been folded into it.
    n = len(parent)
    children = [[] for _ in range(n)]
    root = 0
    for i, p in enumerate(parent):
        if p == -1:
            root = i
        else:
            children[p].append(i)
    order = [root]
    for u in order:
        order.extend(children[u])
    sub = list(value)
    for v in order:
        if v != root:
            up = parent[v]
            sub[up] ^= sub[v]
    return sum(sub) % 1000000007
