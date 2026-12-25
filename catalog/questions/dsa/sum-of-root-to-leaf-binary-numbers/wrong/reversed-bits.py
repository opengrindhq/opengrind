def sum_root_to_leaf(root):
    # Wrong on purpose: weights each bit by its depth, so the root's bit is the least significant one.
    def walk(node, depth, so_far):
        if node is None:
            return 0
        weight = 1 << depth
        so_far += node.val * weight
        if node.left is None and node.right is None:
            return so_far
        return walk(node.left, depth + 1, so_far) + walk(node.right, depth + 1, so_far)

    return walk(root, 0, 0)
