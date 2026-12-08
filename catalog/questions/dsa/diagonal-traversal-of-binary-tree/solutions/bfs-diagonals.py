from collections import deque


def diagonal_traversal(root: TreeNode) -> list[int]:
    if root is None:
        return []
    buckets = {}
    queue = deque([(root, 0)])
    while queue:
        node, diagonal = queue.popleft()
        buckets.setdefault(diagonal, []).append(node.val)
        if node.left is not None:
            queue.append((node.left, diagonal + 1))
        if node.right is not None:
            queue.append((node.right, diagonal))
    result = []
    for diagonal in sorted(buckets):
        result.extend(buckets[diagonal])
    return result
