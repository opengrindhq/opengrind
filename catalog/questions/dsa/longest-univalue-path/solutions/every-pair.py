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
        # row: the edges from a to every node b, or 0 when no equal-value path joins them.
        row = []
        for b in nodes:
            edges = 0
            if a is not b and a.val == b.val:
                # Walk up from a, recording how many steps each ancestor is away.
                up = {}
                x, steps = a, 0
                while x is not None:
                    up[x] = steps
                    x = parent[x]
                    steps += 1
                # Walk up from b until it reaches an ancestor of a: the meeting point.
                top, down_steps = b, 0
                while top not in up:
                    top = parent[top]
                    down_steps += 1
                # Every node on both sides, meeting point included, must hold the same value.
                ok = top.val == a.val
                for start in (a, b):
                    x = start
                    while x is not top:
                        if x.val != a.val:
                            ok = False
                        x = parent[x]
                if ok:
                    edges = up[top] + down_steps
            row.append(edges)
            best = max(best, edges)
    return best
