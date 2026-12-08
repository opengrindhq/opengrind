def is_complete_tree(root: TreeNode) -> bool:
    # Wrong on purpose: checks each node on its own, that a right child never appears without a left child.
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        if node.right is not None and node.left is None:
            return False
        stack.append(node.left)
        stack.append(node.right)
    return True
