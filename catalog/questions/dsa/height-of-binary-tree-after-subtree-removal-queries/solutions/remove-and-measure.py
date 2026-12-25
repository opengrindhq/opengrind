def tree_queries(root, queries):
    answers = []
    for q in queries:
        # Start over for every query: walk the tree, skipping the removed subtree.
        deepest = 0
        stack = [(root, 0)]
        while stack:
            node, d = stack.pop()
            if node.val == q:
                continue
            deepest = max(deepest, d)
            stack.extend((child, d + 1) for child in (node.left, node.right) if child is not None)
        answers.append(deepest)
    return answers
