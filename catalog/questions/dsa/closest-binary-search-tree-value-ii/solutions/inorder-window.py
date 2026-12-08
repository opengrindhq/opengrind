def closest_k_values(root, target, k):
    # An iterative in-order walk gives the values in sorted order without deep recursion.
    values = []
    stack = []
    node = root
    while stack or node:
        while node:
            stack.append(node)
            node = node.left
        node = stack.pop()
        values.append(node.val)
        node = node.right

    # The k nearest values are one run of k neighbours in the sorted list. Find where that run starts.
    lo, hi = 0, len(values) - k
    while lo < hi:
        mid = (lo + hi) // 2
        if abs(target - values[mid]) > abs(values[mid + k] - target):
            lo = mid + 1
        else:
            hi = mid
    return values[lo:lo + k]
