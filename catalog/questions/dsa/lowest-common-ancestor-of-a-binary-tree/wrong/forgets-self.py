def lowest_common_ancestor(root, p, q):
    # Wrong on purpose: a node searches both sides before it checks whether it is p or q itself.
    if root is None:
        return None
    left = lowest_common_ancestor(root.left, p, q)
    right = lowest_common_ancestor(root.right, p, q)
    if left is not None and right is not None:
        return root
    if left is not None or right is not None:
        return left if left is not None else right
    return root if root is p or root is q else None
