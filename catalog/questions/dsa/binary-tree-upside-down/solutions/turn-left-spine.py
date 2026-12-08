def upside_down_binary_tree(root):
    if root is None or root.left is None:
        return root
    new_root = upside_down_binary_tree(root.left)
    root.left.left = root.right
    root.left.right = root
    root.left = None
    root.right = None
    return new_root
