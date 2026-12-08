def has_triple_sum(root, x):
    values = []
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        values.append(node.val)
        stack.append(node.left)
        stack.append(node.right)
    values.sort()
    n = len(values)
    for i in range(n - 2):
        lo, hi = i + 1, n - 1
        target = x - values[i]
        while lo < hi:
            s = values[lo] + values[hi]
            if s == target:
                return True
            if s < target:
                lo += 1
            else:
                hi -= 1
    return False
