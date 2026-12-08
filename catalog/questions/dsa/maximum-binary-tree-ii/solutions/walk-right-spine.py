def insert_into_max_tree(root, val):
    if root is None:
        return TreeNode(val, None, None)
    # val is the last number in the list, so it can only sit on the right side. The first node on the way
    # down that is smaller than val moves under it, as its left child.
    if val > root.val:
        return TreeNode(val, root, None)
    root.right = insert_into_max_tree(root.right, val)
    return root
