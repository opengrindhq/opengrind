from collections import deque


def is_complete_tree(root: TreeNode) -> bool:
    # Wrong on purpose: returns true as soon as the first missing child is read.
    queue = deque([root])
    while queue:
        node = queue.popleft()
        if node is None:
            return True
        queue.append(node.left)
        queue.append(node.right)
    return True
