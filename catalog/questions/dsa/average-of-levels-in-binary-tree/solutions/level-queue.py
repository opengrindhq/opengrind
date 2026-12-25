from collections import deque


def average_of_levels(root: TreeNode) -> list[float]:
    averages = []
    queue = deque([root])
    while queue:
        # The queue holds one whole level and nothing else, so its length now is the level's size.
        size = len(queue)
        total = 0
        for taken in range(1, size + 1):
            node = queue.popleft()
            total += node.val
            if node.left is not None:
                queue.append(node.left)
            if node.right is not None:
                queue.append(node.right)
        average = total / size
        averages.append(average)
    return averages
