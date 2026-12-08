def remove_leaf_nodes(root, target):
    if root is None:
        return None
    # Each node comes before its descendants in this list, so walking it backwards judges children first.
    order, stack = [], [root]
    while stack:
        node = stack.pop()
        order.append(node)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    gone = set()
    for node in reversed(order):
        if node.left is not None and id(node.left) in gone:
            node.left = None
        if node.right is not None and id(node.right) in gone:
            node.right = None
        if node.left is None and node.right is None and node.val == target:
            gone.add(id(node))
    return None if id(root) in gone else root
