def closest_nodes(root, queries):
    values = []
    stack = [root]
    while stack:
        node = stack.pop()
        values.append(node.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    answer = []
    for q in queries:
        below = [v for v in values if v <= q]
        above = [v for v in values if v >= q]
        lower = max(below) if below else -1
        upper = min(above) if above else -1
        answer.append([lower, upper])
    return answer
