from collections import deque


def tree_queries(root, queries):
    # Wrong on purpose: only the removed node's parent is looked at, not the ancestors above it.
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
        node = by_value[q]
        x = parent[node]
        if x is None:
            answers.append(0)
            continue
        other = x.right if x.left is node else x.left
        via = depth[x]
        if other is not None:
            via = max(via, depth[x] + 1 + height[other])
        answers.append(via)
    return answers
