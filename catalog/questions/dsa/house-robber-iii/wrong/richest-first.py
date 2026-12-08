def rob(root):
    # Wrong on purpose: open the richest chest that is still free, with no look ahead.
    neighbours = {}
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        neighbours.setdefault(id(node), [])
        for child in (node.left, node.right):
            if child is not None:
                neighbours.setdefault(id(child), []).append(node)
                neighbours[id(node)].append(child)
                stack.append(child)
    opened = set()
    total = 0
    for node in sorted(order, key=lambda n: -n.val):
        if any(id(other) in opened for other in neighbours[id(node)]):
            continue
        opened.add(id(node))
        total += node.val
    return total
