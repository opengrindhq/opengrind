def longest_zig_zag(root):
    if root is None:
        return 0
    # Put every node in an order where parents come before their children.
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    # left_len: the longest zigzag that starts at the node with a left step. right_len is the mirror.
    left_len = {}
    right_len = {}
    best = 0
    for node in reversed(order):
        key = id(node)
        left_len[key] = 1 + right_len[id(node.left)] if node.left is not None else 0
        right_len[key] = 1 + left_len[id(node.right)] if node.right is not None else 0
        best = max(best, left_len[key], right_len[key])
    return best
