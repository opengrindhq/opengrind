def flatten(head):
    # Visit every node in the new order: a node, then its child list in full, then the node after it.
    order = []
    stack = [head]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        order.append(node)
        stack.append(node.next)
        stack.append(node.child)
    for i, node in enumerate(order):
        node.child = None
        node.prev = order[i - 1] if i > 0 else None
        node.next = order[i + 1] if i + 1 < len(order) else None
    return order[0] if order else None
