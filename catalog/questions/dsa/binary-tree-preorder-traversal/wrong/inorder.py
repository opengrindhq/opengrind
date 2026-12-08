def preorder_traversal(root):
    # Wrong on purpose: the node is written between its two subtrees, which is in-order.
    result = []

    def walk(node):
        if node is None:
            return
        walk(node.left)
        result.append(node.val)
        walk(node.right)

    walk(root)
    return result
