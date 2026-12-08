from collections import deque


def top_view(root):
    # Wrong on purpose: each node overwrites its column, so the bottom-most node wins.
    seen = {}
    queue = deque([(root, 0)])
    while queue:
        node, col = queue.popleft()
        seen[col] = node.val
        if node.left:
            queue.append((node.left, col - 1))
        if node.right:
            queue.append((node.right, col + 1))
    return [seen[c] for c in sorted(seen)]
