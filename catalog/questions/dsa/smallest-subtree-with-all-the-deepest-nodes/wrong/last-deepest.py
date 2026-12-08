from collections import deque


def subtree_with_all_deepest(root):
    # Wrong on purpose: keeps only the last deepest node seen in a level-order walk.
    last = root
    queue = deque([(root, 0)])
    best_depth = -1
    while queue:
        node, depth = queue.popleft()
        if depth >= best_depth:
            best_depth = depth
            last = node
        if node.left is not None:
            queue.append((node.left, depth + 1))
        if node.right is not None:
            queue.append((node.right, depth + 1))
    return last
