def can_split_evenly(root):
    # Wrong on purpose: the root's own total is tested too, though no edge sits above the root.
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        if node.left:
            stack.append(node.left)
        if node.right:
            stack.append(node.right)
    total_of = {}
    for node in reversed(order):
        left = total_of[id(node.left)] if node.left else 0
        right = total_of[id(node.right)] if node.right else 0
        total_of[id(node)] = node.val + left + right
    whole = total_of[id(root)]
    return any(total == whole - total for total in total_of.values())
