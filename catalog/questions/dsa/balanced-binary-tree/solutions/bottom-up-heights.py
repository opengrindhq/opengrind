def is_balanced(root):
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
        gap = abs(left - right)
        if gap > 1:
            return False
        taller = max(left, right)
        height = 1 + taller
        heights[id(node)] = height
    return True
