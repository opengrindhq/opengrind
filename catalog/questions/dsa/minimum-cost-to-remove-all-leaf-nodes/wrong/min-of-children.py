def min_leaf_cut(root):
    # Wrong on purpose: each node takes the cheapest child option instead of paying for every child.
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
        options = []
        for child in (node.left, node.right):
            if child is None:
                continue
            if child.left is None and child.right is None:
                options.append(child.val)
            else:
                options.append(min(child.val, cost[id(child)]))
        cost[id(node)] = min(options) if options else 0
    return cost[id(root)]
