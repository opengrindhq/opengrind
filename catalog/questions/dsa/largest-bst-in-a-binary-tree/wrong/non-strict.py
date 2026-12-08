def largest_bst_size(root):
    # Wrong on purpose: equal values are allowed on either side.
    INF = 10 ** 9
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    empty = (True, 0, INF, -INF)
    info = {}
    best = 0
    for node in reversed(order):
        left = info[id(node.left)] if node.left is not None else empty
        right = info[id(node.right)] if node.right is not None else empty
        if left[0] and right[0] and left[3] <= node.val <= right[2]:
            size = left[1] + right[1] + 1
            best = max(best, size)
            info[id(node)] = (True, size, min(left[2], node.val), max(right[3], node.val))
        else:
            info[id(node)] = (False, 0, 0, 0)
    return best
