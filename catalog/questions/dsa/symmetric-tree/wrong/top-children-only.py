def is_symmetric(root):
    # Wrong on purpose: compares only the two children of the root.
    a, b = root.left, root.right
    if a is None or b is None:
        return a is b
    return a.val == b.val
