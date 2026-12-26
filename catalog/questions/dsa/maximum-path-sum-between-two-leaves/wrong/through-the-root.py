def max_path_sum_between_leaves(root):
    def best_below(node):
        if node.left is None and node.right is None:
            return node.val
        sums = [best_below(child) for child in (node.left, node.right) if child is not None]
        return node.val + max(sums)

    if root.left is None and root.right is None:
        return -1
    left = best_below(root.left) if root.left is not None else 0
    right = best_below(root.right) if root.right is not None else 0
    total = root.val + left + right
    return total
