from collections import deque


def max_level_sum(root: TreeNode) -> int:
    # Wrong on purpose: the best sum starts at zero, so an all-negative tree always answers level one.
    queue = deque([root])
    best_sum = 0
    best_level = 1
    level = 0
    while queue:
        level += 1
        total = 0
        for _ in range(len(queue)):
            node = queue.popleft()
            total += node.val
            if node.left is not None:
                queue.append(node.left)
            if node.right is not None:
                queue.append(node.right)
        if total > best_sum:
            best_sum = total
            best_level = level
    return best_level
