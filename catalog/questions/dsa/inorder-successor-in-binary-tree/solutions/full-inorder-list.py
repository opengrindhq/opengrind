def inorder_successor(root, target):
    order = []
    pending = []
    node = root
    while pending or node:
        while node:
            pending.append(node)
            node = node.left
        visited = pending.pop()
        order.append(visited.val)
        node = visited.right
    i = order.index(target)
    return order[i + 1] if i + 1 < len(order) else -1
