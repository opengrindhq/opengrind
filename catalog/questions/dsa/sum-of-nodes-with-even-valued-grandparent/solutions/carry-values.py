def sum_even_grandparent(root):
    total = 0
    stack = [(root, 1, 1)]
    while stack:
        node, parent, grand = stack.pop()
        if node is None:
            continue
        if grand % 2 == 0:
            total += node.val
        stack.append((node.left, node.val, parent))
        stack.append((node.right, node.val, parent))
    return total
