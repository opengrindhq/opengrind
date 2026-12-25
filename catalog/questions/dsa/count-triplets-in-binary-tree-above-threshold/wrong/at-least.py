def count_triplets(root, x: int) -> int:
    # Wrong on purpose: counts a triplet whose sum equals x.
    if root is None:
        return 0
    count = 0
    stack = [(root, 0, 0, 0)]
    while stack:
        node, depth, grand, parent = stack.pop()
        total = grand + parent + node.val
        if depth >= 2 and total >= x:
            count += 1
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, depth + 1, parent, node.val))
    return count
