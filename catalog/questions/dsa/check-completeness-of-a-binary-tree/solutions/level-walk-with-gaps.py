from collections import deque


def is_complete_tree(root: TreeNode) -> bool:
    # Missing children go into the queue as None, so the walk sees every gap in order.
    pending = deque([root])
    saw_gap = False
    while pending:
        node = pending.popleft()
        if node is None:
            saw_gap = True
            continue
        if saw_gap:
            return False
        pending.append(node.left)
        pending.append(node.right)
    return True
