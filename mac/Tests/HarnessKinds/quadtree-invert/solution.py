def invert(root):
    if root is None:
        return None
    if root.is_leaf:
        root.val = not root.val
    else:
        for c in (root.top_left, root.top_right, root.bottom_left, root.bottom_right):
            invert(c)
    return root
