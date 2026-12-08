from collections import deque


def print_leaf_nodes(tree: list[int]) -> list[int]:
    # Wrong on purpose: leaves are sorted by column and value, so depth is ignored.
    leaves = []
    queue = deque([(tree[0], 0, 0)])
    pos = 1
    while queue:
        value, col, depth = queue.popleft()
        left = tree[pos] if pos < len(tree) else -1
        right = tree[pos + 1] if pos + 1 < len(tree) else -1
        pos += 2
        if left == -1 and right == -1:
            leaves.append((col, value))
        if left != -1:
            queue.append((left, col - 1, depth + 1))
        if right != -1:
            queue.append((right, col + 1, depth + 1))
    leaves.sort()
    return [value for col, value in leaves]
