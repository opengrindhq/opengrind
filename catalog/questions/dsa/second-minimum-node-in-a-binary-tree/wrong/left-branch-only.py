def find_second_minimum_value(root):
    # Wrong on purpose: searches only the left branch, as if the right one could never hold the answer.
    values = []
    stack = [root.left] if root.left is not None else []
    while stack:
        node = stack.pop()
        values.append(node.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    bigger = [v for v in values if v > root.val]
    return min(bigger) if bigger else -1
