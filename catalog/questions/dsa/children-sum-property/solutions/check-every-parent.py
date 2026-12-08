from collections import deque


def check_children_sum(root):
    queue = deque([root])
    while queue:
        node = queue.popleft()
        if node.left is None and node.right is None:
            continue  # leaves have nothing to check
        total = 0
        if node.left is not None:
            total += node.left.val
            queue.append(node.left)
        if node.right is not None:
            total += node.right.val
            queue.append(node.right)
        if node.val != total:
            return False
    return True
