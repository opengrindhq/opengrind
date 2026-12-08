def invert_tree(root):
    # Wrong on purpose: only the top node's children are swapped.
    if root is not None:
        root.left, root.right = root.right, root.left
    return root
