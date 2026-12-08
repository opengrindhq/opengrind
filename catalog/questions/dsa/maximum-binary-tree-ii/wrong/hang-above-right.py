def insert_into_max_tree(root, val):
    # Wrong on purpose: when val is smaller than the root, it is put straight under the root and never walks down the right side.
    if root is None or val > root.val:
        return TreeNode(val, root, None)
    root.right = TreeNode(val, root.right, None)
    return root
