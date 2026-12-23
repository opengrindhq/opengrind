def closest_k_values(root, target, k):
    # An iterative in-order walk gives the values in sorted order without deep recursion.
    values = []
    stack = []
    node = root
    while stack or node:
        while node:
            stack.append(node)
            node = node.left
        current = stack.pop()
        values.append(current.val)
        node = current.right

    # The k nearest values are one run of k neighbours in the sorted list. Find where that run starts.
    lo, hi = 0, len(values) - k
    while lo < hi:
        mid = (lo + hi) // 2
        # Move the run one place right: one value leaves, one joins. Which is nearer?
        leaves, joins = values[mid], values[mid + k]
        before = abs(target - leaves)
        after = abs(joins - target)
        if before > after:
            lo = mid + 1
        else:
            hi = mid
    return values[lo:lo + k]
