from collections import deque


def level_order(root):
    if root is None:
        return []
    levels = []
    pending = deque([root])
    while pending:
        # Count first: every node waiting now is at the same depth.
        size = len(pending)
        level = []
        for i in range(size):
            node = pending.popleft()
            level.append(node.val)
            pending.extend(node.children)
        levels.append(level)
    return levels
