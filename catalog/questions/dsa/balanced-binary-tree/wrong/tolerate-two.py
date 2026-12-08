def is_balanced(root):
    # Wrong on purpose: allows heights to differ by up to two.
    order = []
    pending = [root] if root is not None else []
    while pending:
        node = pending.pop()
        order.append(node)
        for child in (node.left, node.right):
            if child is not None:
                pending.append(child)
    heights = {}
    for node in reversed(order):
        left = heights[id(node.left)] if node.left is not None else 0
        right = heights[id(node.right)] if node.right is not None else 0
        if abs(left - right) > 2:
            return False
        heights[id(node)] = 1 + max(left, right)
    return True
