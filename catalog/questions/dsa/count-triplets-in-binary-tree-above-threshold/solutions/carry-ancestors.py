def count_triplets(root, x: int) -> int:
    if root is None:
        return 0
    count = 0
    # Each entry holds a node, its depth, and the values of its parent and grandparent.
    stack = [(root, 0, 0, 0)]
    while stack:
        node, depth, grand, parent = stack.pop()
        if depth >= 2 and grand + parent + node.val > x:
            count += 1
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, depth + 1, parent, node.val))
    return count
