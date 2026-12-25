def can_split_evenly(root):
    # Parents come before their children in this order, so reversing it handles children first.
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
        total = node.val + left + right
        total_of[id(node)] = total
    whole = total_of[id(root)]
    # The root comes first in the list. It has no edge above it, so it is skipped.
    for node in order[1:]:
        below = total_of[id(node)]
        rest = whole - below
        if below == rest:
            return True
    return False
