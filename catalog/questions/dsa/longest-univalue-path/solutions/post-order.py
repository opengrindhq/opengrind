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
        # bend: the longest equal-value path whose highest node is this one.
        bend = left_run + right_run
        best = max(best, bend)
        # up: what this node hands its parent, its longer side only.
        up = max(left_run, right_run)
        return up

    down(root)
    return best
