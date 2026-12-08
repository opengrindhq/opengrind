from collections import deque


def vertical_order(root):
    # Wrong on purpose: queues the right child before the left, so nodes sharing a row and column come out right to left.
    if root is None:
        return []
    columns = {}
    queue = deque([(root, 0)])
    while queue:
        node, col = queue.popleft()
        columns.setdefault(col, []).append(node.val)
        if node.right:
            queue.append((node.right, col + 1))
        if node.left:
            queue.append((node.left, col - 1))
    return [columns[c] for c in sorted(columns)]
