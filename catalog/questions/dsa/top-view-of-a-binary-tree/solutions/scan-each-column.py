from collections import deque


def top_view(root):
    order = []  # (column, value) in level order
    queue = deque([(root, 0)])
    while queue:
        node, col = queue.popleft()
        order.append((col, node.val))
        if node.left:
            queue.append((node.left, col - 1))
        if node.right:
            queue.append((node.right, col + 1))
    cols = [col for col, _ in order]
    result = []
    for c in range(min(cols), max(cols) + 1):
        # place counts the entries passed over before the first one in column c.
        for place, (col, val) in enumerate(order):
            if col == c:
                result.append(val)
                break
    return result
