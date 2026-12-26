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
        low, high = i + 1, n - 1
        target = x - values[i]
        while low < high:
            pair = values[low] + values[high]
            if pair == target:
                return True
            if pair < target:
                low += 1
            else:
                high -= 1
    return False
