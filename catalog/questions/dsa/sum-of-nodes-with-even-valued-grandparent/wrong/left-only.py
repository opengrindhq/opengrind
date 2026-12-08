def sum_even_grandparent(root):
    # Wrong on purpose: follows only left children, so every right subtree is skipped.
    total = 0
    stack = [(root, 1, 1)]
    while stack:
        node, parent, grand = stack.pop()
        if node is None:
            continue
        if grand % 2 == 0:
            total += node.val
        stack.append((node.left, node.val, parent))
    return total
