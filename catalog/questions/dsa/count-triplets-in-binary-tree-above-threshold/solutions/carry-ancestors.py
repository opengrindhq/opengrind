def count_triplets(root, x: int) -> int:
    if root is None:
        return 0
    count = 0
    # Each entry holds a node, its depth, and the values of its grandparent and parent. A 0 stands for a missing one.
    stack = [(root, 0, 0, 0)]
    while stack:
        node, depth, grand, parent = stack.pop()
        total = grand + parent + node.val
        # A node at depth 0 or 1 has no grandparent, so no triplet ends there.
        if depth >= 2 and total > x:
            count += 1
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, depth + 1, parent, node.val))
    return count
