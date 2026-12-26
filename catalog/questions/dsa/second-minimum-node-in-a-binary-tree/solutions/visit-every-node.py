def find_second_minimum_value(root):
    # The root holds the smallest value. Look at every node for the smallest value above it.
    smallest = root.val
    second = -1
    stack = [root]
    while stack:
        node = stack.pop()
        if node.val != smallest and (second == -1 or node.val < second):
            second = node.val
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return second
