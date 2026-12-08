def closest_value(root: TreeNode, target: int) -> int:
    # Wrong on purpose: on a tie, the later and possibly larger value wins.
    best = root.val
    node = root
    while node is not None:
        if abs(node.val - target) <= abs(best - target):
            best = node.val
        node = node.left if target < node.val else node.right
    return best
