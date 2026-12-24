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
        go_left = go_right = 0
        if node.left is not None:
            after_left = right_len[id(node.left)]
            go_left = 1 + after_left
        if node.right is not None:
            after_right = left_len[id(node.right)]
            go_right = 1 + after_right
        left_len[id(node)] = go_left
        right_len[id(node)] = go_right
        best = max(best, go_left, go_right)
    return best
