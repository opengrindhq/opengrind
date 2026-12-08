def bst_to_gst(root):
    def total_below(node):
        if node is None:
            return 0
        return node.val + total_below(node.left) + total_below(node.right)

    def walk(node):
        if node is None:
            return
        node.val += total_below(node.right)
        walk(node.left)
        walk(node.right)

    walk(root)
    return root
