def increasing_b_s_t(root):
    order = []
    stack = []
    node = root
    while stack or node:
        while node:
            stack.append(node)
            node = node.left
        node = stack.pop()
        order.append(node)
        node = node.right
    dummy = TreeNode(0, None, None)
    tail = dummy
    for item in order:
        item.left = None
        tail.right = item
        tail = item
    tail.right = None
    return dummy.right
