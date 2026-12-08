def path_sum(root, target_sum):
    answers = []
    path = []
    total = 0
    # Each entry is (node, True) when we first reach a node and (node, False) when we leave it.
    pending = [(root, True)] if root is not None else []
    while pending:
        node, entering = pending.pop()
        if not entering:
            total -= node.val
            path.pop()
            continue
        total += node.val
        path.append(node.val)
        if node.left is None and node.right is None and total == target_sum:
            answers.append(list(path))
        pending.append((node, False))
        if node.right is not None:
            pending.append((node.right, True))
        if node.left is not None:
            pending.append((node.left, True))
    return answers
