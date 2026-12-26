from collections import deque


def print_leaf_nodes(tree: list[int]) -> list[int]:
    n = len(tree)
    # Each waiting node is (value, column, depth). Parents take the next two list entries as children.
    queue = deque([(tree[0], 0, 0)])
    leaves = []
    pos = 1
    while queue:
        value, col, depth = queue.popleft()
        left = tree[pos] if pos < n else -1
        right = tree[pos + 1] if pos + 1 < n else -1
        pos += 2
        if left == -1 and right == -1:
            leaves.append((col, depth, value))
        if left != -1:
            queue.append((left, col - 1, depth + 1))
        if right != -1:
            queue.append((right, col + 1, depth + 1))
    leaves.sort()
    result = []
    for leaf in leaves:
        result.append(leaf[2])
    return result
