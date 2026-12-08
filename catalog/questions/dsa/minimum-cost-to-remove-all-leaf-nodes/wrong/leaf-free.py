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
    for node in reversed(order):
        total = 0
        for child in (node.left, node.right):
            if child is not None:
                total += min(child.val, cost.get(id(child), 0))
        cost[id(node)] = total
    return cost[id(root)]
