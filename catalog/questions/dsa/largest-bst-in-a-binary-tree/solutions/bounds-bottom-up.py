def largest_bst_size(root):
    INF = 10 ** 9
    # Preorder list: a parent always comes before its children.
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    # info[id(node)] = (is a search tree, size, smallest value, largest value)
    empty = (True, 0, INF, -INF)
    info = {}
    best = 0
    for node in reversed(order):  # children are processed before their parent
        left = info[id(node.left)] if node.left is not None else empty
        right = info[id(node.right)] if node.right is not None else empty
        ok = left[0] and right[0] and left[3] < node.val < right[2]
        size, lo, hi = 0, 0, 0
        if ok:
            size = left[1] + right[1] + 1
            lo = min(left[2], node.val)
            hi = max(right[3], node.val)
            best = max(best, size)
        info[id(node)] = (ok, size, lo, hi)
    return best
