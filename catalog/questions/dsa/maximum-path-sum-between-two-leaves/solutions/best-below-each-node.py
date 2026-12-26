def max_path_sum_between_leaves(root):
    best = -1

    def best_below(node):
        # up: the largest sum on a path down from this node to a leaf, this node included.
        nonlocal best
        if node.left is None and node.right is None:
            up = node.val
            return up
        if node.left is None:
            right = best_below(node.right)
            up = node.val + right
            return up
        if node.right is None:
            left = best_below(node.left)
            up = node.val + left
            return up
        left = best_below(node.left)
        right = best_below(node.right)
        # total: the largest path whose highest node is this one.
        total = left + node.val + right
        best = max(best, total)
        # A path that goes on to the parent can use only one side.
        up = node.val + max(left, right)
        return up

    best_below(root)
    return best
