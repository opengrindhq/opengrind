def max_path_sum_between_leaves(root):
    best = -1

    def best_below(node):
        # The largest sum from this node down to a leaf below it, this node included.
        nonlocal best
        if node.left is None and node.right is None:
            return node.val
        if node.left is None:
            return node.val + best_below(node.right)
        if node.right is None:
            return node.val + best_below(node.left)
        left = best_below(node.left)
        right = best_below(node.right)
        best = max(best, left + node.val + right)
        return node.val + max(left, right)

    best_below(root)
    return best
