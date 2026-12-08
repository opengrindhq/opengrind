def invert_tree(root):
    # Wrong on purpose: a node with only one child keeps that child on the same side.
    if root is None:
        return None
    if root.left is not None and root.right is not None:
        root.left, root.right = root.right, root.left
    root.left = invert_tree(root.left)
    root.right = invert_tree(root.right)
    return root
