def sum_numbers(root) -> int:
    total = 0
    stack = [(root, root.val)]
    while stack:
        node, number = stack.pop()
        if node.left is None and node.right is None:
            total += number
            continue
        if node.right is not None:
            stack.append((node.right, number * 10 + node.right.val))
        if node.left is not None:
            stack.append((node.left, number * 10 + node.left.val))
    return total
