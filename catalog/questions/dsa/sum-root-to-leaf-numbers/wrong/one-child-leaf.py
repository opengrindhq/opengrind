def sum_numbers(root) -> int:
    # Wrong on purpose: a node with no left child is taken as a leaf, even when it has a right child.
    total = 0
    stack = [(root, root.val)]
    while stack:
        node, number = stack.pop()
        if node.left is None:
            total += number
            continue
        stack.append((node.left, number * 10 + node.left.val))
        if node.right is not None:
            stack.append((node.right, number * 10 + node.right.val))
    return total
