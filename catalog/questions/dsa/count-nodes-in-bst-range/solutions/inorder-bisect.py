def count_in_range(root, lows, highs):
    # Read the tree smallest value first: left side, node, right side.
    values = []
    stack = []
    node = root
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = node.left
        current = stack.pop()
        values.append(current.val)
        node = current.right

    # How many values are below start. The same as bisect_left(values, start).
    def count_below(start):
        lo, hi = 0, len(values)
        while lo < hi:
            mid = (lo + hi) // 2
            value = values[mid]
            if value < start:
                lo = mid + 1
            else:
                hi = mid
        return lo

    # How many values are at or below end. The same as bisect_right(values, end).
    def count_at_most(end):
        lo, hi = 0, len(values)
        while lo < hi:
            mid = (lo + hi) // 2
            value = values[mid]
            if value <= end:
                lo = mid + 1
            else:
                hi = mid
        return lo

    out = []
    for i in range(len(lows)):
        low, high = lows[i], highs[i]
        below = count_below(low)
        upto = count_at_most(high)
        count = upto - below
        out.append(count)
    return out
