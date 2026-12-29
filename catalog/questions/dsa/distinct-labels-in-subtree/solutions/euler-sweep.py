def distinct_in_subtrees(parent: list[int], labels: list[int], queries: list[int]) -> list[int]:
    n = len(parent)
    children = [[] for _ in range(n)]
    for v in range(1, n):
        children[parent[v]].append(v)
    # Walk the tree once; each subtree becomes one run of consecutive positions.
    tin = [0] * n
    tout = [0] * n
    order = []
    stack = [(0, False)]
    while stack:
        v, done = stack.pop()
        if done:
            tout[v] = len(order) - 1
            continue
        tin[v] = len(order)
        order.append(v)
        stack.append((v, True))
        for c in children[v]:
            stack.append((c, False))
    m = len(order)
    # Answer the queries in order of where their range ends.
    by_end = sorted(range(len(queries)), key=lambda i: tout[queries[i]])
    tree = [0] * (m + 1)

    def add(i: int, d: int) -> None:
        # Change every stored sum that covers position i.
        k = i + 1
        while k <= m:
            tree[k] += d
            k += k & -k

    def prefix(i: int) -> int:
        # Sum of positions 0 through i.
        k = i + 1
        s = 0
        while k > 0:
            s += tree[k]
            k -= k & -k
        return s

    last = {}
    answers = [0] * len(queries)
    qi = 0
    for pos in range(m):
        label = labels[order[pos]]
        # Only the latest copy of a label keeps its 1.
        if label in last:
            add(last[label], -1)
        add(pos, 1)
        last[label] = pos
        while qi < len(by_end) and tout[queries[by_end[qi]]] == pos:
            idx = by_end[qi]
            u = queries[idx]
            up_to_end = prefix(pos)
            before = prefix(tin[u] - 1)
            answers[idx] = up_to_end - before
            qi += 1
    return answers
