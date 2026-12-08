def add_one_row(root, val, depth):
    if depth == 1:
        return TreeNode(val, root, None)
    level = [root]
    for _ in range(depth - 2):
        level = [child for node in level for child in (node.left, node.right) if child is not None]
    for node in level:
        if node.left is None and node.right is None:
            continue
        node.left = TreeNode(val, node.left, None)
        node.right = TreeNode(val, None, node.right)
    return root
