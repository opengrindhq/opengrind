def path_sum(root, target_sum):
    if root is None:
        return []
    leaves = []
    pending = [root]
    while pending:
        node = pending.pop()
        if node.left is None and node.right is None:
            leaves.append(node)
        for child in (node.left, node.right):
            if child is not None:
                pending.append(child)
    answers = []
    for leaf in leaves:
        path = find_path(root, leaf)
        total = sum(path)
        if total == target_sum:
            answers.append(path)
    return answers


def find_path(root, target):
    # Search from the root until the target node is reached, and return the values on the way.
    pending = [(root, [root.val])]
    while pending:
        node, path = pending.pop()
        if node is target:
            return path
        if node.right is not None:
            pending.append((node.right, path + [node.right.val]))
        if node.left is not None:
            pending.append((node.left, path + [node.left.val]))
    return []
