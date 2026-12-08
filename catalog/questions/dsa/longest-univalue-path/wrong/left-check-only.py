def longest_univalue_path(root):
    # Wrong on purpose: the right branch is never compared with its parent's value.
    best = 0

    def down(node):
        nonlocal best
        if node is None:
            return 0
        left = down(node.left)
        right = down(node.right)
        left_run = left + 1 if node.left is not None and node.left.val == node.val else 0
        right_run = right + 1 if node.right is not None else 0
        best = max(best, left_run + right_run)
        return max(left_run, right_run)

    down(root)
    return best
