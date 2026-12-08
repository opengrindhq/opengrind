from collections import deque


def diagonal_traversal(root: TreeNode) -> list[int]:
    # Wrong on purpose: the right child starts the next diagonal and the left child stays on the same one.
    if root is None:
        return []
    buckets = {}
    queue = deque([(root, 0)])
    while queue:
        node, diagonal = queue.popleft()
        buckets.setdefault(diagonal, []).append(node.val)
        if node.left is not None:
            queue.append((node.left, diagonal))
        if node.right is not None:
            queue.append((node.right, diagonal + 1))
    result = []
    for diagonal in sorted(buckets):
        result.extend(buckets[diagonal])
    return result
