def min_depth(root):
    # Wrong on purpose: a missing child counts as depth 0.
    if root is None:
        return 0
    return 1 + min(min_depth(root.left), min_depth(root.right))
