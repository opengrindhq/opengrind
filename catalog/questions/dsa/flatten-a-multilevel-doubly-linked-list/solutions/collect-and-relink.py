def flatten(head):
    # Visit every node in the new order: a node, then its child list in full, then the node after it.
    order = []
    stack, placed = [head], 0
    while stack:
        node = stack.pop()
        if node is None:
            continue
        order.append(node)
        stack.append(node.next)
        stack.append(node.child)  # on top, so it is taken first
        placed += 1
    for i in range(placed):
        node = order[i]
        node.child = None
        node.prev = order[i - 1] if i > 0 else None
        node.next = order[i + 1] if i + 1 < placed else None
    return order[0] if placed else None
