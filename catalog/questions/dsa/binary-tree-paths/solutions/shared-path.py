def binary_tree_paths(root):
    paths = []
    values = []

    def walk(node):
        values.append(str(node.val))
        if node.left is None and node.right is None:
            paths.append("->".join(values))
        else:
            if node.left is not None:
                walk(node.left)
            if node.right is not None:
                walk(node.right)
        values.pop()

    if root is not None:
        walk(root)
    return paths
