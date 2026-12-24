from collections import deque


def max_level_sum(root: TreeNode) -> int:
    queue = deque([root])
    best_sum = None
    best_level = 0
    level = 0
    while queue:
        level += 1
        total = 0
        # The queue holds this level and nothing else, so its length now is how many nodes to add.
        size = len(queue)
        for i in range(size):
            node = queue.popleft()
            total += node.val
            if node.left is not None:
                queue.append(node.left)
            if node.right is not None:
                queue.append(node.right)
        if best_sum is None or total > best_sum:
            best_sum = total
            best_level = level
    return best_level
