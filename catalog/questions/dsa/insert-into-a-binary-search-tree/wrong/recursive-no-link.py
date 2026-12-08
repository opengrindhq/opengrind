def insert_into_b_s_t(root, val):
    # Wrong on purpose: the node made by the recursive call is never stored in its parent.
    if root is None:
        return TreeNode(val, None, None)
    if val < root.val:
        insert_into_b_s_t(root.left, val)
    else:
        insert_into_b_s_t(root.right, val)
    return root
