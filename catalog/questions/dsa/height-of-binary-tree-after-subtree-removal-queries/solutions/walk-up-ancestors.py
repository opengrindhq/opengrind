from collections import deque


def tree_queries(root, queries):
    parent = {root: None}
    depth = {root: 0}
    order = []
    queue = deque([root])
    while queue:
        node = queue.popleft()
        order.append(node)
        for child in (node.left, node.right):
            if child is not None:
                parent[child] = node
                depth[child] = depth[node] + 1
                queue.append(child)

    height = {}
    for node in reversed(order):
        h = 0
        for child in (node.left, node.right):
            if child is not None:
                h = max(h, height[child] + 1)
        height[node] = h

    by_value = {node.val: node for node in order}
    answers = []
    for q in queries:
        # Walk from the removed node up to the root, taking the best branch at each ancestor.
        child = by_value[q]
        x = parent[child]
        best = -1
        while x is not None:
            other = x.right if x.left is child else x.left
            via = depth[x]
            if other is not None:
                via = max(via, depth[x] + 1 + height[other])
            best = max(best, via)
            child = x
            x = parent[x]
        answers.append(best)
    return answers
