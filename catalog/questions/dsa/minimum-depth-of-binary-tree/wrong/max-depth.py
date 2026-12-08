def min_depth(root):
    # Wrong on purpose: the deepest leaf instead of the shallowest.
    if root is None:
        return 0
    return 1 + max(min_depth(root.left), min_depth(root.right))
