def sum_even_grandparent(root):
    # Wrong on purpose: checks the parent's value instead of the grandparent's.
    total = 0
    stack = [(root, 1)]
    while stack:
        node, parent = stack.pop()
        if node is None:
            continue
        if parent % 2 == 0:
            total += node.val
        stack.append((node.left, node.val))
        stack.append((node.right, node.val))
    return total
