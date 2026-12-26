def sum_even_grandparent(root):
    total = 0
    # Each entry: a node, its parent's value and its grandparent's value.
    # Nothing is above the root, so both start at 1: odd, so it never counts.
    stack = [(root, 1, 1)]
    while stack:
        node, parent, grand = stack.pop()
        if grand % 2 == 0:
            total += node.val
        for child in (node.left, node.right):
            if child is not None:
                # One level down, this node is the parent and its parent is the grandparent.
                stack.append((child, node.val, parent))
    return total
