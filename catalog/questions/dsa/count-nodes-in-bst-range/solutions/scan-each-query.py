def count_in_range(root, lows, highs):
    out = []
    for i in range(len(lows)):
        low, high = lows[i], highs[i]
        count = 0
        # Look at every node, in any order.
        stack = [root]
        while stack:
            node = stack.pop()
            if node is None:
                continue
            if low <= node.val <= high:
                count += 1
            stack.append(node.left)
            stack.append(node.right)
        out.append(count)
    return out
