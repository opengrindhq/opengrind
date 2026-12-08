def can_split_evenly(root):
    # Collect the nodes parents first, so reversing the list visits children before their parents.
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
    total_of = {}
    for node in reversed(order):
        s = node.val
        if node.left is not None:
            s += total_of[id(node.left)]
        if node.right is not None:
            s += total_of[id(node.right)]
        total_of[id(node)] = s
    whole = total_of[id(root)]
    return any(2 * total_of[id(node)] == whole for node in order[1:])
