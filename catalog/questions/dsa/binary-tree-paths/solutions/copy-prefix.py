def binary_tree_paths(root):
    paths = []

    def walk(node, so_far):
        here = str(node.val) if so_far is None else so_far + "->" + str(node.val)
        if node.left is None and node.right is None:
            paths.append(here)
            return
        if node.left is not None:
            walk(node.left, here)
        if node.right is not None:
            walk(node.right, here)

    if root is not None:
        walk(root, None)
    return paths
