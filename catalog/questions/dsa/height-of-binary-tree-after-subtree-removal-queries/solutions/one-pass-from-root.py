from collections import deque


def tree_queries(root, queries):
    # Parents come before children in this order.
    order = []
    depth = {root: 0}
    queue = deque([root])
    while queue:
        node = queue.popleft()
        order.append(node)
        for child in (node.left, node.right):
            if child is not None:
                depth[child] = depth[node] + 1
                queue.append(child)

    height = {}
    for node in reversed(order):
        h = 0
        for child in (node.left, node.right):
            if child is not None:
                h = max(h, height[child] + 1)
        height[node] = h

    # best[node]: the deepest remaining depth if the subtree of `node` were removed, looking at its ancestors only.
    best = {root: -1}
    for node in order:
        for child, other in ((node.left, node.right), (node.right, node.left)):
            if child is None:
                continue
            via = depth[node]
            if other is not None:
                via = max(via, depth[node] + 1 + height[other])
            best[child] = max(best[node], via)

    by_value = {node.val: node for node in order}
    return [best[by_value[q]] for q in queries]
