from collections import deque


def bottom_view(root):
    # Wrong on purpose: a node only replaces the column's entry when it is strictly deeper.
    seen = {}  # column -> (depth, value)
    queue = deque([(root, 0, 0)])
    while queue:
        node, col, depth = queue.popleft()
        if col not in seen or depth > seen[col][0]:
            seen[col] = (depth, node.val)
        if node.left:
            queue.append((node.left, col - 1, depth + 1))
        if node.right:
            queue.append((node.right, col + 1, depth + 1))
    return [seen[c][1] for c in sorted(seen)]
