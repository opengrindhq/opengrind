def sufficient_subset(root, limit):
    if root is None:
        return None
    # Each node with the total of its path from the root. A parent is always listed before its children.
    order = []
    stack = [(root, root.val)]
    while stack:
        node, total = stack.pop()
        order.append((node, total))
        if node.left is not None:
            stack.append((node.left, total + node.left.val))
        if node.right is not None:
            stack.append((node.right, total + node.right.val))
    alive = {}
    for node, total in reversed(order):
        if node.left is None and node.right is None:
            keep = total >= limit
        else:
            if node.left is not None and not alive[id(node.left)]:
                node.left = None
            if node.right is not None and not alive[id(node.right)]:
                node.right = None
            keep = node.left is not None or node.right is not None
        alive[id(node)] = keep
    return root if alive[id(root)] else None
