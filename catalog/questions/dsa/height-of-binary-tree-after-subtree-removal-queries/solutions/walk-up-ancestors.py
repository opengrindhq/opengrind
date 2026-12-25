def tree_queries(root, queries):
    # Every value is unique, so a node's value is its key in each map below.
    parent = {root.val: None}
    depth = {root.val: 0}
    order = [root]  # level order: the loop reaches the children it adds, parents always first
    for node in order:
        for child in (node.left, node.right):
            if child is not None:
                parent[child.val] = node
                depth[child.val] = depth[node.val] + 1
                order.append(child)

    height = {}
    for node in reversed(order):
        height[node.val] = max((height[c.val] + 1 for c in (node.left, node.right) if c is not None), default=0)

    by_value = {node.val: node for node in order}
    answers = []
    for q in queries:
        # Walk from the removed node up to the root, taking the best branch at each ancestor.
        child = by_value[q]
        x = parent[q]
        best = -1
        while x is not None:
            other = x.right if x.left is child else x.left
            d = depth[x.val]
            h = height[other.val] if other is not None else -1  # no other side: only x itself is left
            via = d + 1 + h
            best = max(best, via)
            child = x
            x = parent[x.val]
        answers.append(best)
    return answers
