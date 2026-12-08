def has_triple_sum(root, x):
    # Wrong on purpose: the same node may be counted more than once.
    values = []
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        values.append(node.val)
        stack.append(node.left)
        stack.append(node.right)
    n = len(values)
    for i in range(n):
        for j in range(i, n):
            for k in range(j, n):
                if values[i] + values[j] + values[k] == x:
                    return True
    return False
