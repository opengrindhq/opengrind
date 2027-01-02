from collections import deque


def deepest_right_leaf(tree):
    best, best_depth = -1, -1
    pending = deque([(tree, 0, False)])
    while pending:
        node, depth, is_right = pending.popleft()
        is_leaf = node.left is None and node.right is None
        # Depth never drops during the walk and each level goes left to right, so >= keeps the rightmost deepest leaf.
        if is_leaf and is_right and depth >= best_depth:
            best, best_depth = node.val, depth
        if node.left is not None:
            pending.append((node.left, depth + 1, False))
        if node.right is not None:
            pending.append((node.right, depth + 1, True))
    return best
