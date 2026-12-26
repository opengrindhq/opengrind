def count_triplets(root, x: int) -> int:
    # Wrong on purpose: counts only triplets whose last node is a leaf.
    if root is None:
        return 0
    count = 0
    stack = [(root, 0, 0, 0)]
    while stack:
        node, depth, grand, parent = stack.pop()
        is_leaf = node.left is None and node.right is None
        total = grand + parent + node.val
        if is_leaf and depth >= 2 and total > x:
            count += 1
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, depth + 1, parent, node.val))
    return count
