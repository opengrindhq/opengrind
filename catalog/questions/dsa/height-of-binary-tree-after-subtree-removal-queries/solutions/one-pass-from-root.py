def tree_queries(root, queries):
    # Every value is unique, so a node's value is its key in each map below.
    depth = {root.val: 0}
    order = [root]  # level order: the loop reaches the children it adds, parents always first
    for node in order:
        for child in (node.left, node.right):
            if child is not None:
                depth[child.val] = depth[node.val] + 1
                order.append(child)

    height = {}
    for node in reversed(order):
        height[node.val] = max((height[c.val] + 1 for c in (node.left, node.right) if c is not None), default=0)

    # best[v]: the greatest depth still in the tree once the subtree of the node holding v is removed.
    best = {root.val: -1}
    for node in order:
        d = depth[node.val]
        above = best[node.val]  # what stays when `node` itself goes also stays when only a child goes
        for child, other in ((node.left, node.right), (node.right, node.left)):
            if child is None:
                continue
            h = height[other.val] if other is not None else -1  # no other side: only `node` itself is left
            via = d + 1 + h
            kept = max(above, via)
            best[child.val] = kept

    return [best[q] for q in queries]
