from collections import deque


def level_order(root):
    # Wrong on purpose: copied from a binary tree walk, so only the first two children are queued.
    if root is None:
        return []
    levels = []
    queue = deque([root])
    while queue:
        level = []
        for _ in range(len(queue)):
            node = queue.popleft()
            level.append(node.val)
            queue.extend(node.children[:2])
        levels.append(level)
    return levels
