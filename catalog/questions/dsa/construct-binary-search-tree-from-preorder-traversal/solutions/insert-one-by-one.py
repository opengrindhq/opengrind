def bst_from_preorder(preorder):
    def insert(node, value):
        if node is None:
            return TreeNode(value)
        if value < node.val:
            node.left = insert(node.left, value)
        else:
            node.right = insert(node.right, value)
        return node

    root = None
    for value in preorder:
        root = insert(root, value)
    return root
