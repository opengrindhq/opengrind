from collections import deque


def construct_complete_tree(values: list[int]):
    root = TreeNode(values[0], None, None)
    for k in range(1, len(values)):
        child = TreeNode(values[k], None, None)
        # Read the tree level by level until a node has room.
        queue = deque([root])
        while queue:
            node = queue.popleft()
            if node.left is None:
                node.left = child
                break
            if node.right is None:
                node.right = child
                break
            queue.append(node.left)
            queue.append(node.right)
    return root
