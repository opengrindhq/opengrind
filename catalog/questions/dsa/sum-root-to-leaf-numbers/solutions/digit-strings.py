def sum_numbers(root) -> int:
    total = 0
    stack = [(root, str(root.val))]
    while stack:
        node, digits = stack.pop()
        if node.left is None and node.right is None:
            total += int(digits)
            continue
        if node.right is not None:
            stack.append((node.right, digits + str(node.right.val)))
        if node.left is not None:
            stack.append((node.left, digits + str(node.left.val)))
    return total
