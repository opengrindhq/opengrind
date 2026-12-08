from collections import deque


def max_between(root, x, y):
    # Wrong on purpose: returns the first node in level order whose value is in range.
    low, high = min(x, y), max(x, y)
    queue = deque([root])
    while queue:
        node = queue.popleft()
        if node is None:
            continue
        if low <= node.val <= high:
            return node.val
        queue.append(node.left)
        queue.append(node.right)
    return -1
