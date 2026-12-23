def closest_value(root: TreeNode, target: int) -> int:
    best = root
    waiting = [root]
    while waiting:
        node = waiting.pop()
        gap = abs(node.val - target)
        best_gap = abs(best.val - target)
        if gap < best_gap or (gap == best_gap and node.val < best.val):
            best = node
        if node.right is not None:
            waiting.append(node.right)
        if node.left is not None:
            waiting.append(node.left)
    return best.val
