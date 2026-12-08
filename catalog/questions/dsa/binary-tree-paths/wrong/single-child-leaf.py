def binary_tree_paths(root):
    # Wrong on purpose: a node with only one child is taken as a leaf.
    paths = []
    values = []

    def walk(node):
        values.append(str(node.val))
        if node.left is None or node.right is None:
            paths.append("->".join(values))
        else:
            walk(node.left)
            walk(node.right)
        values.pop()

    if root is not None:
        walk(root)
    return paths
