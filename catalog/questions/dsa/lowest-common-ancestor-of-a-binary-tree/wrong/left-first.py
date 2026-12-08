def lowest_common_ancestor(root, p, q):
    # Wrong on purpose: the first node found on the left side is handed up without looking on the right.
    if root is None or root is p or root is q:
        return root
    left = lowest_common_ancestor(root.left, p, q)
    if left is not None:
        return left
    return lowest_common_ancestor(root.right, p, q)
