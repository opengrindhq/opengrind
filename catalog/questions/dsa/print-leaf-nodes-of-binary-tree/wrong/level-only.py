from collections import deque


def print_leaf_nodes(tree: list[int]) -> list[int]:
    # Wrong on purpose: leaves come out in plain walk order, ignoring horizontal position.
    leaves = []
    queue = deque([tree[0]])
    pos = 1
    while queue:
        value = queue.popleft()
        left = tree[pos] if pos < len(tree) else -1
        right = tree[pos + 1] if pos + 1 < len(tree) else -1
        pos += 2
        if left == -1 and right == -1:
            leaves.append(value)
        if left != -1:
            queue.append(left)
        if right != -1:
            queue.append(right)
    return leaves
