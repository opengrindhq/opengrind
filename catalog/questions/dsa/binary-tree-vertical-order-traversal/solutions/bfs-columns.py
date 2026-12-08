from collections import deque


def vertical_order(root):
    if root is None:
        return []
    columns = {}
    # Breadth-first order visits each row top to bottom, and left before right within a row.
    queue = deque([(root, 0)])
    while queue:
        node, col = queue.popleft()
        columns.setdefault(col, []).append(node.val)
        if node.left:
            queue.append((node.left, col - 1))
        if node.right:
            queue.append((node.right, col + 1))
    return [columns[c] for c in sorted(columns)]
