def path_sum(root, target_sum):
    # Wrong on purpose: records a path as soon as its total hits the target, even at a node with children.
    answers = []
    path = []

    def walk(node, total):
        if node is None:
            return
        path.append(node.val)
        total += node.val
        if total == target_sum:
            answers.append(list(path))
        walk(node.left, total)
        walk(node.right, total)
        path.pop()

    walk(root, 0)
    return answers
