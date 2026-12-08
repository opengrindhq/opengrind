def find_tilt(root):
    # Wrong on purpose: only the root's tilt is counted.
    def tree_sum(node):
        if node is None:
            return 0
        return node.val + tree_sum(node.left) + tree_sum(node.right)

    if root is None:
        return 0
    return abs(tree_sum(root.left) - tree_sum(root.right))
