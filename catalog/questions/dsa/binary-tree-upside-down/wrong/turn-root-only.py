def upside_down_binary_tree(root):
    # Wrong on purpose: turns only the root, and its writes replace the links to everything below the left child.
    if root is None or root.left is None:
        return root
    new_root = root.left
    new_root.left = root.right
    new_root.right = root
    root.left = None
    root.right = None
    return new_root
