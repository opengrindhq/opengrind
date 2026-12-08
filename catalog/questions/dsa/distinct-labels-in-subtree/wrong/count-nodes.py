def distinct_in_subtrees(parent: list[int], labels: list[int], queries: list[int]) -> list[int]:
    # Wrong on purpose: counts the nodes in each subtree and ignores that labels can repeat.
    n = len(parent)
    children = [[] for _ in range(n)]
    for v in range(1, n):
        children[parent[v]].append(v)
    size = [1] * n
    order = []
    stack = [0]
    while stack:
        v = stack.pop()
        order.append(v)
        stack.extend(children[v])
    for v in reversed(order):
        for c in children[v]:
            size[v] += size[c]
    return [size[u] for u in queries]
