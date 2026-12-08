def sum_numbers(root) -> int:
    # Wrong on purpose: each digit is given a place value that grows going down, so the leaf's digit is the most significant.
    total = 0
    stack = [(root, root.val, 1)]
    while stack:
        node, number, place = stack.pop()
        if node.left is None and node.right is None:
            total += number
            continue
        if node.right is not None:
            stack.append((node.right, number + node.right.val * place * 10, place * 10))
        if node.left is not None:
            stack.append((node.left, number + node.left.val * place * 10, place * 10))
    return total
