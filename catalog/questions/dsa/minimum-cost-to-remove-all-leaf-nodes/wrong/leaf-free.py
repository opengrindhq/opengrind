def min_leaf_cut(root):
    # Wrong on purpose: a leaf whose edge is kept is treated as costing nothing.
    if root is None:
        return 0
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
    cost = {}
    for parent in reversed(order):
        cost[id(parent)] = 0
        for child in (parent.left, parent.right):
            if child is None:
                continue
            so_far = cost[id(parent)]
            below = cost[id(child)]
            price = min(child.val, below)
            total = so_far + price
            cost[id(parent)] = total
    return cost[id(root)]
