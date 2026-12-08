def closest_value(root: TreeNode, target: int) -> int:
    best = root.val
    node = root
    while node is not None:
        new_gap = abs(node.val - target)
        best_gap = abs(best - target)
        if new_gap < best_gap or (new_gap == best_gap and node.val < best):
            best = node.val
        node = node.left if target < node.val else node.right
    return best
