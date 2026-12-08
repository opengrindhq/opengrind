def inorder_successor(root, target):
    order = []
    stack = []
    node = root
    while stack or node:
        while node:
            stack.append(node)
            node = node.left
        node = stack.pop()
        order.append(node.val)
        node = node.right
    i = order.index(target)
    return order[i + 1] if i + 1 < len(order) else -1
