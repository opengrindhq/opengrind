def inorder_successor(root, p):
    order = []

    def walk(node):
        if node is None:
            return
        walk(node.left)
        order.append(node)
        walk(node.right)

    walk(root)
    for i, node in enumerate(order):
        if node.val == p.val:
            return order[i + 1] if i + 1 < len(order) else None
    return None
