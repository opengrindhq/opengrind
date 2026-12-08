def is_stable(values: list[int], parent: list[int]) -> str:
    # Wrong on purpose: a node equal to its descendants' average is treated as stable.
    n = len(values)
    children = [[] for _ in range(n)]
    root = -1
    for i, p in enumerate(parent):
        if p == -1:
            root = i
        else:
            children[p].append(i)
    order = []
    stack = [root]
    while stack:
        u = stack.pop()
        order.append(u)
        stack.extend(children[u])
    sub_sum = list(values)
    sub_cnt = [1] * n
    for u in reversed(order):
        d_cnt = sub_cnt[u] - 1
        d_sum = sub_sum[u] - values[u]
        if d_cnt > 0 and values[u] * d_cnt < d_sum:
            return "UNSTABLE"
        if parent[u] != -1:
            sub_sum[parent[u]] += sub_sum[u]
            sub_cnt[parent[u]] += sub_cnt[u]
    return "STABLE"
