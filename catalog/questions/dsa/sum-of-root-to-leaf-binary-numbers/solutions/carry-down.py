def sum_root_to_leaf(root):
    def walk(node, so_far):
        if node is None:
            return 0
        so_far = so_far * 2 + node.val
        if node.left is None and node.right is None:
            return so_far
        return walk(node.left, so_far) + walk(node.right, so_far)

    return walk(root, 0)
