def find_bottom_left_value(root):
    # Wrong on purpose: >= instead of >, so a later node on the same deepest row replaces the first one.
    best_depth = -1
    answer = root.val
    stack = [(root, 0)]
    while stack:
        node, depth = stack.pop()
        if depth >= best_depth:
            best_depth = depth
            answer = node.val
        if node.right is not None:
            stack.append((node.right, depth + 1))
        if node.left is not None:
            stack.append((node.left, depth + 1))
    return answer
