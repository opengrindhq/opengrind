def has_triple_sum(root, x):
    # Wrong on purpose: assumes the root is always one of the three nodes.
    others = []
    stack = [root.left, root.right]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        others.append(node.val)
        stack.append(node.left)
        stack.append(node.right)
    n = len(others)
    for i in range(n):
        for j in range(i + 1, n):
            total = root.val + others[i] + others[j]
            if total == x:
                return True
    return False
