def path_sum(root, target_sum):
    # Wrong on purpose: stops after the first matching path.
    answers = []
    path = []

    def walk(node, total):
        if node is None or answers:
            return
        path.append(node.val)
        total += node.val
        if node.left is None and node.right is None and total == target_sum:
            answers.append(list(path))
        walk(node.left, total)
        walk(node.right, total)
        path.pop()

    walk(root, 0)
    return answers
