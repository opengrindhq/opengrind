def find_second_minimum_value(root):
    # The root holds the smallest value, so only values above it can be the answer.
    smallest = root.val
    second = -1
    stack = [root]
    while stack:
        node = stack.pop()
        if node.val != smallest:
            # Everything below a larger value is at least as large, so there is no need to go further down.
            if second == -1 or node.val < second:
                second = node.val
            continue
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return second
