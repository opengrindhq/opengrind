from collections import deque


def top_view(root):
    seen = {}  # column -> value of the first node met there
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
