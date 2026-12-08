def binary_tree_paths(root):
    # Wrong on purpose: the value is never removed on the way back up.
    paths = []
    values = []

    def walk(node):
        values.append(str(node.val))
        if node.left is None and node.right is None:
            paths.append("->".join(values))
        if node.left is not None:
            walk(node.left)
        if node.right is not None:
            walk(node.right)

    if root is not None:
        walk(root)
    return paths
