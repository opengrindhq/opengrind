def subtree_with_all_deepest(root):
    # The number of nodes on the longest way down from node.
    def height(node):
        if node is None:
            return 0
        return 1 + max(height(node.left), height(node.right))

    node = root
    while True:
        left = height(node.left)
        right = height(node.right)
        if left == right:
            # Both sides reach the deepest level, so only this node holds all the deepest nodes.
            return node
        if left > right:
            node = node.left
        else:
            node = node.right
