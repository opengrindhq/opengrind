from collections import deque


def bottom_view(root):
    # Wrong on purpose: the first node met in a column keeps it, as in the top view.
    seen = {}
    queue = deque([(root, 0)])
    while queue:
        node, col = queue.popleft()
        if col not in seen:
            seen[col] = node.val
        if node.left:
            queue.append((node.left, col - 1))
        if node.right:
            queue.append((node.right, col + 1))
    return [seen[c] for c in sorted(seen)]
