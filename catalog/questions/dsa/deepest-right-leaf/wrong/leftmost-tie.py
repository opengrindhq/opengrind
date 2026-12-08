from collections import deque


def deepest_right_leaf(tree):
    # Wrong on purpose: the strict comparison keeps the first deepest right leaf, so ties go to the leftmost.
    best, best_depth = -1, -1
    queue = deque([(tree, 0, False)])
    while queue:
        node, depth, is_right = queue.popleft()
        is_leaf = node.left is None and node.right is None
        if is_leaf and is_right and depth > best_depth:
            best, best_depth = node.val, depth
        if node.left is not None:
            queue.append((node.left, depth + 1, False))
        if node.right is not None:
            queue.append((node.right, depth + 1, True))
    return best
