from collections import deque


def is_complete_tree(root: TreeNode) -> bool:
    # Missing children go into the queue as None, so the walk sees every gap in order.
    queue = deque([root])
    saw_gap = False
    while queue:
        node = queue.popleft()
        if node is None:
            saw_gap = True
            continue
        if saw_gap:
            return False
        queue.append(node.left)
        queue.append(node.right)
    return True
