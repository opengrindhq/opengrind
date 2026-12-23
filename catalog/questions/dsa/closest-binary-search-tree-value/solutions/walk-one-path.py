def closest_value(root: TreeNode, target: int) -> int:
    best = root
    node = root
    while node is not None:
        gap = abs(node.val - target)
        best_gap = abs(best.val - target)
        if gap < best_gap or (gap == best_gap and node.val < best.val):
            best = node
        # The side not taken holds only values farther from the target than this node.
        node = node.left if target < node.val else node.right
    return best.val
