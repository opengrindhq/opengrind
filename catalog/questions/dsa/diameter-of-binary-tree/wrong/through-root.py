def diameter_of_binary_tree(root):
    # Wrong on purpose: only the path through the root is measured.
    def height(node):
        if node is None:
            return 0
        return 1 + max(height(node.left), height(node.right))

    if root is None:
        return 0
    return height(root.left) + height(root.right)
