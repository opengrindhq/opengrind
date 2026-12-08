def tree_queries(root, queries):
    answers = []
    for q in queries:
        # Rebuild the picture for every query: walk the tree, skipping the removed subtree.
        deepest = 0
        stack = [(root, 0)]
        while stack:
            node, d = stack.pop()
            if node.val == q:
                continue
            deepest = max(deepest, d)
            for child in (node.left, node.right):
                if child is not None:
                    stack.append((child, d + 1))
        answers.append(deepest)
    return answers
