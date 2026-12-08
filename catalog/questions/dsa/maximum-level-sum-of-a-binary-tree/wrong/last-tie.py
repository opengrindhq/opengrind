from collections import deque


def max_level_sum(root: TreeNode) -> int:
    # Wrong on purpose: a later level with an equal sum replaces the earlier one.
    queue = deque([root])
    best_sum = None
    best_level = 0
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
        if best_sum is None or total >= best_sum:
            best_sum = total
            best_level = level
    return best_level
