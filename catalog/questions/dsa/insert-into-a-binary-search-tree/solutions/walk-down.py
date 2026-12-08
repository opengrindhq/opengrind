def insert_into_b_s_t(root, val):
    if root is None:
        return TreeNode(val, None, None)
    node = root
    while True:
        if val < node.val:
            if node.left is None:
                node.left = TreeNode(val, None, None)
                return root
            node = node.left
        else:
            if node.right is None:
                node.right = TreeNode(val, None, None)
                return root
            node = node.right
