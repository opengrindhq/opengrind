def longest_univalue_path(root):
    if root is None:
        return 0
    parent = {root: None}
    nodes = [root]
    for node in nodes:
        for child in (node.left, node.right):
            if child is not None:
                parent[child] = node
                nodes.append(child)
    best = 0
    for a in nodes:
        # Walk up from a, recording how many steps each ancestor is away.
        up = {}
        x, steps = a, 0
        while x is not None:
            up[x] = steps
            x, steps = parent[x], steps + 1
        # row: the edges from a to every node b, or 0 when no equal-value path joins them.
        row = [0] * len(nodes)
        for j, b in enumerate(nodes):
            if a is b or a.val != b.val:
                continue
            # Walk up from b until it reaches an ancestor of a: the meeting point.
            top, down_steps = b, 0
            while top not in up:
                top, down_steps = parent[top], down_steps + 1
            # Every node on both sides, meeting point included, must hold the same value.
            x = a
            while x is not top and x.val == a.val:
                x = parent[x]
            y = b
            while y is not top and y.val == a.val:
                y = parent[y]
            if x is top and y is top and top.val == a.val:
                row[j] = up[top] + down_steps
                best = max(best, row[j])
    return best
