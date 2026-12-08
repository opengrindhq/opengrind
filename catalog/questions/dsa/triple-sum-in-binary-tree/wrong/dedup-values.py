def has_triple_sum(root, x):
    # Wrong on purpose: repeated values are dropped, so equal nodes count once.
    seen = set()
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        seen.add(node.val)
        stack.append(node.left)
        stack.append(node.right)
    values = sorted(seen)
    n = len(values)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                if values[i] + values[j] + values[k] == x:
                    return True
    return False
