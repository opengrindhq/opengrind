def longest_univalue_path(root):
    best = 0

    def down(node):
        # Longest run of equal values going down from node, in edges.
        nonlocal best
        if node is None:
            return 0
        left = down(node.left)
        right = down(node.right)
        # A branch counts only when its child holds the same value as node.
        left_run = left + 1 if node.left is not None and node.left.val == node.val else 0
        right_run = right + 1 if node.right is not None and node.right.val == node.val else 0
        best = max(best, left_run + right_run)
        return max(left_run, right_run)

    down(root)
    return best
