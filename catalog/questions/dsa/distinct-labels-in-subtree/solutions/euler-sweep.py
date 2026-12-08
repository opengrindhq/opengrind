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
        i += 1
        while i <= m:
            tree[i] += d
            i += i & -i

    def prefix(i: int) -> int:
        # Sum of positions 0 through i.
        i += 1
        s = 0
        while i > 0:
            s += tree[i]
            i -= i & -i
        return s

    last = {}
    answers = [0] * len(queries)
    qi = 0
    for pos in range(m):
        c = labels[order[pos]]
        if c in last:
            add(last[c], -1)
        add(pos, 1)
        last[c] = pos
        while qi < len(by_end) and tout[queries[by_end[qi]]] == pos:
            idx = by_end[qi]
            answers[idx] = prefix(pos) - prefix(tin[queries[idx]] - 1)
            qi += 1
    return answers
