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
    for node in reversed(order):
        total = 0
        for child in (node.left, node.right):
            if child is None:
                continue
            if child.left is None and child.right is None:
                total += child.val
            else:
                total += min(child.val, cost[id(child)])
        cost[id(node)] = total
    return cost[id(root)]
