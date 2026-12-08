def diameter_of_binary_tree(root):
    # Wrong on purpose: the deepest root-to-leaf path is taken as the diameter.
    def height(node):
        if node is None:
            return 0
        return 1 + max(height(node.left), height(node.right))

    if root is None:
        return 0
    return height(root) - 1
