def is_stable(values: list[int], parent: list[int]) -> str:
    n = len(values)
    children = [[] for _ in range(n)]
    root = -1
    for i, p in enumerate(parent):
        if p == -1:
            root = i
        else:
            children[p].append(i)

    # An order that lists every parent before its children.
    order = []
    stack = [root]
    while stack:
        v = stack.pop()
        order.append(v)
        stack.extend(children[v])

    # A subtree is a node and everything below it. Each one starts as the node alone.
    subtree_sum = list(values)
    subtree_count = [1] * n
    for u in reversed(order):
        # The children have already handed up their subtrees. Leave the node itself out.
        sum_below = subtree_sum[u] - values[u]
        count_below = subtree_count[u] - 1
        scaled = values[u] * count_below  # compared with the sum, so nothing is divided
        if count_below > 0 and scaled <= sum_below:
            return "UNSTABLE"
        if u != root:
            subtree_sum[parent[u]] += subtree_sum[u]
            subtree_count[parent[u]] += subtree_count[u]
    return "STABLE"
