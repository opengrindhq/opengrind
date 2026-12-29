def min_leaf_cut(root):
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
            leaf = child.left is None and child.right is None
            below = float("inf") if leaf else cost[id(child)]
            price = min(child.val, below)
            total = so_far + price
            cost[id(parent)] = total
    return cost[id(root)]
