def count_in_range(root, lows, highs):
    out = []
    for lo, hi in zip(lows, highs):
        count = 0
        stack = [root]
        while stack:
            node = stack.pop()
            if node is None:
                continue
            if lo <= node.val <= hi:
                count += 1
            stack.append(node.left)
            stack.append(node.right)
        out.append(count)
    return out
